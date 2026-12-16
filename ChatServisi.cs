using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Chatbot;

public class ChatServisi
{
    private static readonly HttpClient httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromSeconds(120)
    };

    private const string OllamaBaseUrl = "http://localhost:11434";
    private List<ChatMessage> conversationHistory = new();

    public string SelectedModel { get; set; } = "llama3.2:latest";
    public string SystemPrompt { get; set; } = "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı olan, açık, kibar ve Türkçe yanıt veren bir ders asistanısın.";
    public IReadOnlyList<ChatMessage> History => conversationHistory.AsReadOnly();

    public async Task<List<string>> GetInstalledModelsAsync()
    {
        try
        {
            using HttpResponseMessage response = await httpClient.GetAsync($"{OllamaBaseUrl}/api/tags");
            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Ollama model listesi alınamadı (HTTP {(int)response.StatusCode}).");

            string json = await response.Content.ReadAsStringAsync();
            var tagsResponse = JsonSerializer.Deserialize<OllamaTagsResponse>(json);

            var modelNames = tagsResponse?.Models?
                .Select(m => m.Name)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Distinct()
                .ToList() ?? new List<string>();

            return modelNames;
        }
        catch (HttpRequestException)
        {
            throw new Exception("Ollama servisine bağlanılamadı (http://localhost:11434). Lütfen Ollama uygulamasının çalıştığından emin olun.");
        }
        catch (TaskCanceledException)
        {
            throw new Exception("Ollama servisinden yanıt alınırken zaman aşımı oluştu.");
        }
    }

    public async Task<ChatMessage> SendMessageAsync(string userText)
    {
        if (string.IsNullOrWhiteSpace(userText))
            throw new ArgumentException("Lütfen boş olmayan bir mesaj yazınız.");

        if (string.IsNullOrWhiteSpace(SelectedModel))
            throw new InvalidOperationException("Lütfen geçerli bir model seçiniz.");

        var userMessage = new ChatMessage("user", userText.Trim());
        conversationHistory.Add(userMessage);

        try
        {
            var payloadMessages = new List<OllamaApiMessage>();

            if (!string.IsNullOrWhiteSpace(SystemPrompt))
            {
                payloadMessages.Add(new OllamaApiMessage
                {
                    Role = "system",
                    Content = SystemPrompt.Trim()
                });
            }

            foreach (var msg in conversationHistory)
            {
                payloadMessages.Add(new OllamaApiMessage
                {
                    Role = msg.Role,
                    Content = msg.Content
                });
            }

            var requestBody = new OllamaChatRequest
            {
                Model = SelectedModel,
                Messages = payloadMessages,
                Stream = false
            };

            string jsonPayload = JsonSerializer.Serialize(requestBody);
            using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            using HttpResponseMessage response = await httpClient.PostAsync($"{OllamaBaseUrl}/api/chat", content);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Ollama API hatası (HTTP {(int)response.StatusCode}): {errorBody}");
            }

            string responseJson = await response.Content.ReadAsStringAsync();
            var chatResponse = JsonSerializer.Deserialize<OllamaChatResponse>(responseJson);

            string assistantReply = chatResponse?.Message?.Content?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(assistantReply))
                throw new InvalidOperationException("Modelden boş yanıt döndü.");

            var assistantMessage = new ChatMessage("assistant", assistantReply);
            conversationHistory.Add(assistantMessage);
            return assistantMessage;
        }
        catch (HttpRequestException ex)
        {
            conversationHistory.Remove(userMessage);
            if (ex.Message.StartsWith("Ollama API hatası"))
                throw;

            throw new Exception("Ollama servisine erişilemedi (http://localhost:11434). Lütfen bilgisayarınızda Ollama servisinin açık olduğundan emin olun.");
        }
        catch (TaskCanceledException)
        {
            conversationHistory.Remove(userMessage);
            throw new Exception("Dil modelinin yanıt vermesi zaman aşımına uğradı. Daha hafif bir model seçmeyi deneyebilirsiniz.");
        }
        catch (Exception)
        {
            conversationHistory.Remove(userMessage);
            throw;
        }
    }

    public void ClearHistory()
    {
        conversationHistory.Clear();
    }

    public void SaveHistoryToFile(string filePath)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(conversationHistory, options);
        File.WriteAllText(filePath, json, new UTF8Encoding(true));
    }

    public List<ChatMessage> LoadHistoryFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Sohbet geçmişi dosyası bulunamadı.", filePath);

        string json = File.ReadAllText(filePath, Encoding.UTF8);
        var loaded = JsonSerializer.Deserialize<List<ChatMessage>>(json);

        if (loaded == null)
            throw new InvalidDataException("Dosya geçerli bir sohbet geçmişi içermiyor.");

        conversationHistory = loaded;
        return conversationHistory.ToList();
    }
}

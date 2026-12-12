using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public class CeviriServisi
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public async Task<string> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.");

            if (kaynakDil == hedefDil)
                return metin;

            string encodedMetin = Uri.EscapeDataString(metin);
            string url = $"https://api.mymemory.translated.net/get?q={encodedMetin}&langpair={kaynakDil}|{hedefDil}";

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string jsonCevap = await response.Content.ReadAsStringAsync();

                using (JsonDocument doc = JsonDocument.Parse(jsonCevap))
                {
                    JsonElement root = doc.RootElement;

                    if (root.TryGetProperty("responseStatus", out JsonElement statusElement))
                    {
                        int status = statusElement.GetInt32();
                        if (status != 200)
                        {
                            string detay = root.GetProperty("responseDetails").GetString();
                            throw new Exception($"API Hatası: {detay}");
                        }
                    }

                    string cevrilenMetin = root
                        .GetProperty("responseData")
                        .GetProperty("translatedText")
                        .GetString();

                    return cevrilenMetin ?? "Çeviri sonucu alınamadı.";
                }
            }
            catch (HttpRequestException)
            {
                throw new Exception("İnternet bağlantısı yok veya çeviri sunucusuna ulaşılamıyor.");
            }
            catch (TaskCanceledException)
            {
                throw new Exception("İstek zaman aşımına uğradı. Lütfen tekrar deneyin.");
            }
        }
    }
}
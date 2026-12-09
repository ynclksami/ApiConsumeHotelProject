using DtoLayer.Dtos.TutorialDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace WebUI.Views.ViewComponents.Default
{
    public class _tutorial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _tutorial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("http://localhost:5186/api/Tutorial");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<TutorialDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}

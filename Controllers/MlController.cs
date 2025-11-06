using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sprint1.Services;

namespace Sprint1.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class MlController : ControllerBase
    {
        private readonly MlService _mlService;

        public MlController(MlService mlService)
        {
            _mlService = mlService;
        }

        /// <summary>
        /// Retorna a previsão a partir de um valor numérico (exemplo ML.NET).
        /// </summary>
        [HttpGet("predict")]
        [Authorize]
        public ActionResult<float> Predict([FromQuery] float value)
        {
            var prediction = _mlService.Predict(value);
            return Ok(prediction);
        }
    }
}

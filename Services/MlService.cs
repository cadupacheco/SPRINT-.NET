using Microsoft.ML;

namespace Sprint1.Services
{
    public class MlService
    {
        private readonly string _modelPath;
        private readonly MLContext _mlContext;

        public MlService(IConfiguration configuration)
        {
            _mlContext = new MLContext();
            _modelPath = configuration.GetValue<string>("ML:ModelPath") ?? "ml-model.zip";
        }

        // Método de previsão de exemplo: recebe uma feature numérica e retorna uma previsão simples
        public float Predict(float feature)
        {
            // Exemplo simples sem modelo treinado: função linear fictícia
            return feature * 1.5f + 2.0f;
        }
    }
}

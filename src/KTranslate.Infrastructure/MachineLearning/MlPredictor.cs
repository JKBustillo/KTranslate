using System;
using System.IO;
using Microsoft.ML;

namespace KTranslate.Infrastructure.MachineLearning
{
    public class MlPredictor<TInput, TOutput> : IPredictor<TInput, TOutput>
        where TInput: class
        where TOutput: class, new()
    {
        public bool Loaded { get; private set; }

        private readonly MLContext _context;
        // PredictionEngine is not thread-safe: parallel OCR engines corrupt its buffers and Predict never returns
        private readonly object _predictorLock = new object();
        private ITransformer _model;
        private PredictionEngine<TInput, TOutput> _predictor;

        public MlPredictor()
        {
            this._context = new MLContext();
            this.Loaded = false;
        }

        public void LoadModel(string path)
        {
            if (!File.Exists(path))
            {
                throw new ArgumentException($"Model '{path}' is not found");
            }

            lock (_predictorLock)
            {
                if (Loaded)
                {
                    UnloadModel();
                }

                _model = _context.Model.Load(path, out var schema);
                _predictor = _context.Model.CreatePredictionEngine<TInput, TOutput>(_model);
                Loaded = true;
            }
        }

        public void UnloadModel()
        {
            lock (_predictorLock)
            {
                Dispose();
                Loaded = false;
                _model = null;
                _predictor = null;
            }
        }

        public TOutput PredictResult(TInput input)
        {
            lock (_predictorLock)
            {
                if (!Loaded)
                {
                    throw new InvalidOperationException("Model is not loaded");
                }

                return _predictor.Predict(input);
            }
        }

        public void Dispose()
        {
            lock (_predictorLock)
            {
                _predictor?.Dispose();
            }
        }
    }
}

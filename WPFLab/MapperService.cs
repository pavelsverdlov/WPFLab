using AutoMapper;
using Microsoft.Extensions.Logging;

namespace WPFLab {
    public sealed class MapperService {
        sealed class Logger : ILoggerFactory {
            public void AddProvider(ILoggerProvider provider) { }
            public ILogger CreateLogger(string categoryName) => null;
            public void Dispose() { }
        }

        private readonly IMapper mapper;

        public MapperService() {
            var configuration = new MapperConfiguration(cfg => {
                RegisterMaping(cfg);
            }, new Logger());

            // Use CreateMapper() with the latest AutoMapper and validate configuration early.
            mapper = configuration.CreateMapper();
            configuration.AssertConfigurationIsValid();
        }

        // Keep the existing name/signature so existing code calling RegisterMaping continues to work.
        private void RegisterMaping(IMapperConfigurationExpression cfg) {
            // Register maps or add profiles here, for example:
            // cfg.CreateMap<Source, Destination>();
            // or: cfg.AddProfile(new SomeProfile());
        }

        public TDestination Map<TSource, TDestination>(TSource source) => mapper.Map<TDestination>(source);

    }
}

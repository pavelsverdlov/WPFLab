using System;

using Microsoft.Extensions.DependencyInjection;

namespace WPFLab {
    public interface IDependencyResolverService {
        T Resolve<T>() where T : class;
        object Resolve(Type type);
    }
    public interface IDependencyRegisterService {
        IDependencyRegisterService Register<T, TIm>() where T : class where TIm : class, T;
        IDependencyRegisterService Register<T>() where T : class;
        IDependencyRegisterService Register<T>(Func<IServiceProvider, T> implementationFactory) where T : class;
        IDependencyRegisterService RegisterAsSingleton<T, TIm>() where T : class where TIm : class, T;
        IDependencyRegisterService RegisterTransient<T>() where T : class;
    }

    sealed class IoCService : IDependencyRegisterService, IDependencyResolverService {
        readonly ServiceCollection service;
        ServiceProvider? container;

        public bool IsBuilt { get; internal set; }

        public IoCService() {
            service = new ServiceCollection();
            //service.AddLogging();


            IsBuilt = false;
        }

        public void Build() {
            _ = Register<IDependencyResolverService>(x => this);
            container = service.BuildServiceProvider();

            //var factory = container.GetService<ILoggerFactory>();
            //factory.AddNLog();
            //factory.ConfigureNLog("nlog.config");

            IsBuilt = true;
        }

        public T Resolve<T>() where T : class {
            if (!IsBuilt) {
                throw DependencyInjectionException.ServiceNotBuilt;
            }

            return container.GetService<T>();
        }
        public object Resolve(Type type) {
            if (!IsBuilt) {
                throw DependencyInjectionException.ServiceNotBuilt;
            }

            return container.GetService(type);
        }

        public IDependencyRegisterService Register<T>() where T : class {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddScoped<T>();
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService RegisterTransient<T>() where T : class {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddTransient<T>();
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService Register<T>(Func<IServiceProvider, T> implementationFactory) where T : class {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddScoped<T>(implementationFactory);
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService Register<T, TIm>()
            where T : class
            where TIm : class, T {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddScoped<T, TIm>();
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService RegisterAsSingleton<T, TIm>() where T : class where TIm : class, T {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddSingleton<T, TIm>();
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService RegisterAsSingleton<T>() where T : class {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddSingleton<T>();
            IsBuilt = false;
            return this;
        }
        public IDependencyRegisterService RegisterAsSingleton<T>(Func<IServiceProvider, T> implementationFactory) where T : class {
            if (IsBuilt) {
                throw DependencyInjectionException.ServiceIsBuilt;
            }

            _ = service.AddSingleton<T>(implementationFactory);
            IsBuilt = false;
            return this;
        }
    }
}

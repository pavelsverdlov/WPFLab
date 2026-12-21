namespace WPFLab {
    public static class WpfLabDependencyExtenstions {
        public static IDependencyRegisterService RegisterApplication<T>(this IDependencyRegisterService service, T app) where T : LabApplication {
            _ = service.Register<T>(x => app);
            _ = service.Register<LabApplication>(x => app);
            _ = service.Register(_ => app.Dispatcher);
            return service;
        }
        public static IDependencyRegisterService RegisterUnhandledExceptionHandler(this IDependencyRegisterService service) {
            _ = service.Register<UnhandledExceptionHandler>();
            return service;
        }
        //public static IDependencyRegisterService RegisterAppLoger<IImp>(this IDependencyRegisterService service)
        //    where IImp : class, IAppLogger  {
        //    service.Register<IAppLogger, IImp>();
        //    return service;
        //}
        public static IDependencyRegisterService RegisterDialogManager<TDialogManager>(this IDependencyRegisterService service)
            where TDialogManager : DialogManager {
            _ = service.Register<TDialogManager>();
            return service;
        }




        public static IDependencyResolverService UseUnhandledExceptionHandler(this IDependencyResolverService service) {
            service.Resolve<UnhandledExceptionHandler>().StartHandling();
            return service;
        }
        public static IDependencyResolverService RemoveUnhandledExceptionHandler(this IDependencyResolverService service) {
            service.Resolve<UnhandledExceptionHandler>().StopHandling();
            return service;
        }

    }
}

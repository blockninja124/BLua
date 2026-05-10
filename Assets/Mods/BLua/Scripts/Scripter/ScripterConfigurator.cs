using Bindito.Core;
using Timberborn.TemplateInstantiation;
using Timberborn.Automation;

namespace Mods.BLua.Scripts.Scripter
{
    [Context("Game")]
    internal class ScripterConfigurator : Configurator
    {
        protected override void Configure()
        {
            Bind<Scripter>().AsTransient();
    
            MultiBind<TemplateModule>().ToProvider(ProvideTemplateModule).AsSingleton();
        }

        private static TemplateModule ProvideTemplateModule()
        {
            TemplateModule.Builder builder = new TemplateModule.Builder();
            builder.AddDecorator<ScripterSpec, Scripter>();
            builder.AddDecorator<Scripter, AutomatorIlluminator>();
            return builder.Build();
        }
    }
}
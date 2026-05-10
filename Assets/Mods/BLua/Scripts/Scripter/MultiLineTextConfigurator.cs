using Bindito.Core;
using Timberborn.TemplateInstantiation;

namespace Mods.BLua.Scripts.Scripter
{
    [Context("Game")]
    internal class MultiLineTextConfigurator : Configurator
    {
        protected override void Configure()
        {
            Bind<MultiLineTextComponent>().AsTransient();
        }
    }
}
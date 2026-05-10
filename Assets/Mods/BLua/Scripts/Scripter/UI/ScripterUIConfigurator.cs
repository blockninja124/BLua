using Bindito.Core;
using Timberborn.AutomationBuildingsUI;
using Timberborn.EntityPanelSystem;

namespace Mods.BLua.Scripts.Scripter.UI
{
	[Context("Game")]
    internal class ScripterUIConfigurator : Configurator
    {
	    private class EntityPanelModuleProvider : IProvider<EntityPanelModule>
	    {
		    private readonly ScripterFragment _scripterFragment;

		    public EntityPanelModuleProvider(ScripterFragment scripterFragment)
		    {
			    _scripterFragment = scripterFragment;
		    }

		    public EntityPanelModule Get()
		    {
			    EntityPanelModule.Builder builder = new EntityPanelModule.Builder();
			    builder.AddTopFragment(_scripterFragment);
			    return builder.Build();
		    }
	    }

	    protected override void Configure()
	    {
		    Bind<ScripterFragment>().AsSingleton();
		    MultiBind<EntityPanelModule>().ToProvider<EntityPanelModuleProvider>().AsSingleton();
	    }
    }
}
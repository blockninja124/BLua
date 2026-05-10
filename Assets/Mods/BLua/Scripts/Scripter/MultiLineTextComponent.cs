using Timberborn.BaseComponentSystem;
using Timberborn.Persistence;

namespace Mods.BLua.Scripts.Scripter
{
    public class MultiLineTextComponent : BaseComponent, IPersistentEntity
    {
        public static readonly ComponentKey ComponentKey = new ComponentKey(nameof(MultiLineTextComponent));
        public static readonly PropertyKey<string> TextKey = new PropertyKey<string>(nameof(Text));

        private string _text = "";

        public string Text => _text;

        public void SetText(string text)
        {
            _text = text;
        }

        public void Save(IEntitySaver entitySaver)
        {
            entitySaver.Set(TextKey, _text);
        }

        public void Load(IEntityLoader entityLoader)
        {
            if (entityLoader.Has(TextKey))
                _text = entityLoader.Get(TextKey);
        }
    }
}
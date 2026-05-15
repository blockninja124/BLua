using System;
using System.Runtime.CompilerServices;
using System.Text;
using Timberborn.BlueprintSystem;

namespace Mods.BLua.Scripts.Scripter
{
    
    public record ScripterSpec : ComponentSpec {
        [Serialize]
        public string Text { get; set; }
        
        protected override 
#nullable enable
            Type EqualityContract => typeof (ScripterSpec);

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append(nameof (ScripterSpec));
            builder.Append(" { ");
            if (PrintMembers(builder))
                builder.Append(' ');
            builder.Append('}');
            return builder.ToString();
        }

        protected override bool PrintMembers(StringBuilder builder) => base.PrintMembers(builder);

        public override int GetHashCode() => base.GetHashCode();

        public ScripterSpec()
        {
        }
    }

}
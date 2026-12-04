using System;
using System.Collections.Generic;
using System.Reflection;
using Piranha.Extend;
using Piranha.Extend.Blocks;
using Piranha.Extend.Fields;

namespace Piranha.Acceptance.Drivers
{
    /// <summary>
    /// Drives the Piranha core library in-process. This is the only class
    /// that touches Piranha core types. The reading-time helper is bound by
    /// reflection so the acceptance project compiles before the helper exists:
    /// a scenario then fails for the missing behavior, never for a build error.
    /// </summary>
    public sealed class LibraryDriver : IAcceptanceDriver
    {
        /// <summary>Block kind that becomes a <c>TextBlock</c>.</summary>
        public const string TextKind = "text";

        /// <summary>Block kind that becomes an <c>HtmlBlock</c>.</summary>
        public const string HtmlKind = "html";

        private readonly Assembly _assembly = typeof(Block).Assembly;

        /// <summary>Resolves a public type of the core assembly by full name.</summary>
        /// <param name="target">The full type name.</param>
        /// <returns>The observation; ok when the type exists.</returns>
        public Result Fetch(string target)
        {
            var type = _assembly.GetType(target, false, true);
            var observation = new Dictionary<string, object>
            {
                ["kind"] = "library",
                ["value"] = type == null ? null : type.FullName,
            };
            return new Result(type != null, observation);
        }

        /// <summary>
        /// Invokes a public static method "Full.Type.Name.Method" of the core
        /// assembly. <c>parameters["blocks"]</c> is a list of (kind, text) pairs
        /// that the driver turns into the blocks of a post.
        /// </summary>
        /// <param name="action">The full method name.</param>
        /// <param name="parameters">The named arguments.</param>
        /// <returns>The observation; <c>value</c> holds the method's result.</returns>
        public Result Exec(string action, IReadOnlyDictionary<string, object> parameters)
        {
            var split = action == null ? -1 : action.LastIndexOf('.');
            var type = split > 0 ? _assembly.GetType(action.Substring(0, split), false, true) : null;
            var method = type == null
                ? null
                : type.GetMethod(
                    action.Substring(split + 1),
                    BindingFlags.Public | BindingFlags.Static,
                    null,
                    new[] { typeof(IEnumerable<Block>) },
                    null);
            if (method == null)
            {
                var missing = new Dictionary<string, object>
                {
                    ["kind"] = "library",
                    ["error"] = "no public static method \"" + action + "(IEnumerable<Block>)\"",
                };
                return new Result(false, missing);
            }

            object blocksValue;
            var pairs = parameters != null && parameters.TryGetValue("blocks", out blocksValue)
                ? blocksValue as IEnumerable<KeyValuePair<string, string>>
                : null;
            var blocks = BuildBlocks(pairs);
            var observation = new Dictionary<string, object>
            {
                ["kind"] = "library",
                ["value"] = method.Invoke(null, new object[] { blocks }),
            };
            return new Result(true, observation);
        }

        private static List<Block> BuildBlocks(IEnumerable<KeyValuePair<string, string>> pairs)
        {
            var blocks = new List<Block>();
            if (pairs == null)
            {
                return blocks;
            }
            foreach (var pair in pairs)
            {
                if (pair.Key == HtmlKind)
                {
                    blocks.Add(new HtmlBlock { Body = new HtmlField { Value = pair.Value } });
                }
                else if (pair.Key == TextKind)
                {
                    blocks.Add(new TextBlock { Body = new TextField { Value = pair.Value } });
                }
                else
                {
                    throw new ArgumentException("Unknown block kind \"" + pair.Key + "\".");
                }
            }
            return blocks;
        }
    }
}

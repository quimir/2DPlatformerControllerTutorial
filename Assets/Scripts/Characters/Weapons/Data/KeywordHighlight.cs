using System;
using UnityEngine;

namespace Characters.Weapons.Data
{
    [Serializable]
    public class KeywordHighlight
    {
        public string Keyword;
        [ColorUsage(true,true)]
        public Color HighlightColor;
    }
}

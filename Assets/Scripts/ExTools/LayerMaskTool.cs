using UnityEngine;

namespace ExTools
{
    public static class LayerMaskTool
    {
        /// <summary>
        /// Converts a LayerMask to its corresponding layer number.
        /// </summary>
        /// <param name="layer_mask">The LayerMask to be converted.</param>
        /// <returns>The layer number corresponding to the given LayerMask.</returns>
        public static int LayerMaskToLayer(this LayerMask layer_mask)
        {
            int layer_number = 0;
            int layer = layer_mask.value;
            while (layer>1)
            {
                layer >>= 1;
                layer_number++;
            }

            return layer_number;
        }
    }
}
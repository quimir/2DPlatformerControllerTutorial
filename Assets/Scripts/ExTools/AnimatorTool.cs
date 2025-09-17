using UnityEngine;

namespace ExTools
{
    public static class AnimatorTool
    {
        /// <summary>
        /// Converts a string into a hashed integer that can be used for animator parameter references.
        /// </summary>
        /// <param name="str">The string to be converted to a hash.</param>
        /// <returns>The integer hash representation of the input string.</returns>
        public static int ToAnimatorHash(this string str)
        {
            return Animator.StringToHash(str);
        }
    }
}

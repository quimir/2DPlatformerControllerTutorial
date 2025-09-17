using System;

namespace Characters.Core.ComponentInterface
{
    public interface IFacingProvider
    {
        int FacingDirection { get; }
        event Action<int> OnFacingChanged;
    }
}

using Characters.Core.CoreComponent;
using NodeCanvas.Framework;

namespace Characters.Core.BehaviourTree
{
    public abstract class CharacterActionTask : ActionTask<CharacterCore>
    {
        protected CharacterMovement movement;
        protected CharacterHealthComponent health;
        protected CharacterCollisionSenses senses;
        protected CharacterCore character_core_;
        protected override string OnInit()
        {
            character_core_ = agent;
            movement = agent.GetCharacterComponent<CharacterMovement>();
            health = agent.GetCharacterComponent<CharacterHealthComponent>();
            senses = agent.GetCharacterComponent<CharacterCollisionSenses>();
            
            if (!movement || !health || !senses||!character_core_)
            {
                return "Missing a required CharacterComponent on the agent.";
            }
        
            return null;
        }
    }
}

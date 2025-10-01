using System.Collections.Generic;

namespace Characters.Weapons.Data.WeaponEventPipeline
{
    public class EventPipeline<T>
    {
        private struct PipelineNode
        {
            public readonly PipelineEvent.PipelineProcessor<T> Processor;
            public readonly int Priority;

            public PipelineNode(PipelineEvent.PipelineProcessor<T> processor, int priority)
            {
                Processor = processor;
                Priority = priority;
            }
        }
        
        private readonly List<PipelineNode> pipeline_nodes_ = new();

        public void Subscribe(PipelineEvent.PipelineProcessor<T> processor, int priority = PipelinePriority.Normal)
        {
            var new_node=new PipelineNode(processor, priority);

            int i = 0;
            while (i < pipeline_nodes_.Count && pipeline_nodes_[i].Priority>=priority)
            {
                i++;
            }
            
            pipeline_nodes_.Insert(i, new_node);
        }

        public void Unsubscribe(PipelineEvent.PipelineProcessor<T> processor)
        {
            pipeline_nodes_.RemoveAll(node => node.Processor == processor);
        }

        public void Invoke(T payload)
        {
            foreach (var node in pipeline_nodes_)
            {
                bool should_continue = node.Processor.Invoke(payload);
                if (!should_continue)
                {
                    break;
                }
            }
        }
    }
}

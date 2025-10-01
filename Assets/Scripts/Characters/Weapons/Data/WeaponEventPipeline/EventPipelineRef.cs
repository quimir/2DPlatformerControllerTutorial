using System.Collections.Generic;

namespace Characters.Weapons.Data.WeaponEventPipeline
{
    /// <summary>
    /// Represents a reference to an event pipeline that processes events of a specified type.
    /// This class facilitates subscribing, unsubscribing, and invoking processors with specified priorities in the pipeline.
    /// </summary>
    /// <typeparam name="T">
    /// The type of payload processed by the event pipeline.
    /// </typeparam>
    public class EventPipelineRef<T>
    {
        /// <summary>
        /// Represents a reference to a node in the event pipeline.
        /// Each node encapsulates a processor reference and its associated priority, enabling the pipeline
        /// to organize and execute processors based on their defined priorities.
        /// </summary>
        private struct PipelineNodeRef
        {
            public readonly PipelineEvent.PipelineProcessorRef<T> ProcessorRef;
            public readonly int Priority;
            
            public PipelineNodeRef(PipelineEvent.PipelineProcessorRef<T> processorRef, int priority)
            {
                ProcessorRef = processorRef;
                Priority = priority;
            }
        }
        
        private readonly List<PipelineNodeRef> pipeline_nodes_ = new();

        /// <summary>
        /// Subscribes a processor to the event pipeline with the specified priority.
        /// The processor will be invoked based on its priority when events are processed in the pipeline.
        /// </summary>
        /// <param name="processorRef">
        /// A delegate representing the processor function to be added to the event pipeline.
        /// </param>
        /// <param name="priority">
        /// The priority of the processor within the pipeline. Higher priority processors are executed first.
        /// Defaults to the normal priority level if not specified.
        /// </param>
        public void Subscribe(PipelineEvent.PipelineProcessorRef<T> processorRef,
            int priority = PipelinePriority.Normal)
        {
            var new_node=new PipelineNodeRef(processorRef, priority);

            int i = 0;
            while (i < pipeline_nodes_.Count && pipeline_nodes_[i].Priority>=priority)
            {
                i++;
            }
            
            pipeline_nodes_.Insert(i, new_node);
        }

        /// <summary>
        /// Removes a processor from the event pipeline, ensuring it is no longer invoked during event processing.
        /// </summary>
        /// <param name="processorRef">
        /// A delegate representing the processor function to be removed from the event pipeline.
        /// </param>
        public void Unsubscribe(PipelineEvent.PipelineProcessorRef<T> processorRef)
        {
            pipeline_nodes_.RemoveAll(node => node.ProcessorRef == processorRef);
        }

        /// <summary>
        /// Invokes all processors in the event pipeline for the specified payload.
        /// The processors are executed sequentially based on their priority, and processing
        /// may cease early if a processor indicates to stop further processing.
        /// </summary>
        /// <param name="payload">
        /// A reference to the payload object to be processed by the pipeline.
        /// The payload may be modified by the processors as needed.
        /// </param>
        public void Invoke(ref T payload)
        {
            foreach (var node in pipeline_nodes_)
            {
                bool should_continue = node.ProcessorRef.Invoke(ref payload);
                if (!should_continue)
                {
                    break;
                }
            }
        }
    }
}

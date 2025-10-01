namespace Characters.Weapons.Data.WeaponEventPipeline
{
    public class PipelineEvent
    {
        /// <summary>
        /// A delegate that defines a reference-based processor function for handling pipeline events.
        /// </summary>
        /// <typeparam name="T">
        /// The type of the payload that the processor function will handle.
        /// </typeparam>
        /// <param name="payload">
        /// A reference to the payload instance to be processed. May be modified during processing.
        /// </param>
        /// <returns>
        /// A boolean value indicating whether the processing was successful or should continue further.
        /// </returns>
        public delegate bool PipelineProcessorRef<T>(ref T payload);

        /// <summary>
        /// A delegate that defines a value-based processor function for handling pipeline events.
        /// </summary>
        /// <typeparam name="T">
        /// The type of the payload that the processor function will process.
        /// </typeparam>
        /// <param name="payload">
        /// The instance of the payload to be processed. May be modified during processing.
        /// </param>
        /// <returns>
        /// A boolean value indicating if processing should continue. False interrupts the pipeline.
        /// </returns>
        public delegate bool PipelineProcessor<T>(T payload);
    }
}

using System;
using UnityEngine;

namespace UnityMediator
{
    public class MessangePayload : Payload<string>
    {
        public Agent Source { get; set; }
        public override string Content { get; set; }
        
        private MessangePayload() {}

        public override void Visit<T>(T visitable)
        {
            Debug.Log($"{visitable.name} received message from {Source.name}: {Content}");
            // Eexcute logic on visitable here
        }

        public class Builder
        {
            readonly MessangePayload payload = new MessangePayload();
            
            public Builder(Agent source) =>  payload.Source = source;

            public Builder WithContent(string content)
            {
                payload.Content = content;
                return this;
            }
            
            public MessangePayload Build() => payload;
        }
    }
}
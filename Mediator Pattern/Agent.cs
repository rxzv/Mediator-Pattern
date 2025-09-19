using System;
using UnityEngine;

namespace UnityMediator
{
    [RequireComponent(typeof(AgentMotor))]
    public class Agent : MonoBehaviour, IVisitable
    {
        IGoapMultithread goapSystem;
        Mediator<Agent> mediator;
        AgentMotor motor;

        public AgentStatus Status { get; set; } = AgentStatus.Active;

        private void Start()
        {
            goapSystem = ServiceLocator.For(this).Get<GoapFactory<Agent>>().CreateMultithread(this);
            mediator = ServiceLocator.For(this).Get<Mediator<Agent>>();
            motor = GetComponent<AgentMotor>();
        }

        private void OnDestroy() => mediator.Deregister(this);

        private void Update()
        {
            motor.Move(goapSystem.Update(Time.deltaTime));
            
            // If keypress 1 send message to all nearby agents
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Send(new MessangePayload.Builder(this).WithContent("Hello").Build(), IsNearby);
            }
        }
        
        void Send(IVisitor message) => mediator.Broadcast(this, message);
        void Send(IVisitor message, Func<Agent, bool> predicate) => mediator.Broadcast(this, message, predicate);

        const float k_radius = 5.0f;
        Func<Agent, bool> IsNearby => target => Vector3.Distance(transform.position, target.transform.position) <= k_radius;
        
        public void Accept(IVisitor message) => message.Visit(this);

        public void PlanActions(AgentAction goal) => goapSystem.PlanActions(goal);
    }

    public enum AgentStatus
    {
        Active,
        Rest
    }

    // noop:
    
    public class AgentAction
    {
    }

    internal class GoapFactory<T>
    {
        public IGoapMultithread CreateMultithread(Agent agent)
        {
            throw new NotImplementedException();
        }
    }

    public class AgentMotor
    {
        public void Move(object update)
        {
            throw new NotImplementedException();
        }
    }

    internal interface IGoapMultithread
    {
        object Update(float deltaTime);
        void PlanActions(AgentAction goal);
    }
}
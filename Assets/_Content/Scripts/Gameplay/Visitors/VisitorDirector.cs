using System;
using _Content.Scripts.Gameplay.Dialogue;
using _Content.Scripts.Gameplay.Flow;
using _Content.Scripts.Gameplay.GameZones;
using _Content.Scripts.Gameplay.Orders;
using UnityEngine;
using VContainer.Unity;

namespace _Content.Scripts.Gameplay.Visitors
{
    public sealed class VisitorDirector : IStartable, ITickable, IDisposable
    {
        private readonly VisitorStageRig _rig;
        private readonly IVisitorQueue _queue;
        private readonly ICharacterSelector _selector;
        private readonly IZoneSettleService _settle;
        private readonly IZoneCameraService _zones;
        private readonly IGameFlowService _flow;
        private readonly IDialogueService _dialogue;
        private readonly IOrderService _orders;

        private CharacterDefinition _current;
        private OrderDefinition _pendingOrder;
        private VisitorState _state;
        private float _nextTimer;
        private float _waitTimer;

        public VisitorDirector(VisitorStageRig rig, IVisitorQueue queue, ICharacterSelector selector,
            IZoneCameraService zones, IGameFlowService flow, IZoneSettleService settle,
            IDialogueService dialogue, IOrderService orders)
        {
            _rig = rig;
            _queue = queue;
            _selector = selector;
            _zones = zones;
            _flow = flow;
            _settle = settle;
            _dialogue = dialogue;
            _orders = orders;
        }

        public void Start()
        {
            _rig.Agent.Appeared += OnAppeared;
            _rig.Agent.Departed += OnDeparted;
            _flow.StateChanged += OnStateChanged;
            _dialogue.Closed += OnDialogueClosed;
            _dialogue.EffectRequested += OnEffect;
            _nextTimer = _rig.Pool.NextDelay;
        }

        public void Dispose()
        {
            _rig.Agent.Appeared -= OnAppeared;
            _rig.Agent.Departed -= OnDeparted;
            _flow.StateChanged -= OnStateChanged;
            _dialogue.Closed -= OnDialogueClosed;
            _dialogue.EffectRequested -= OnEffect;
        }

        public void Tick()
        {
            if (_flow.State != GameState.Playing)
                return;

            if (_state == VisitorState.Waiting)
            {
                TickWaiting();
                return;
            }

            if (_state != VisitorState.Idle)
                return;

            _nextTimer -= Time.deltaTime;
            if (_nextTimer > 0f || _zones.CurrentZone != ZoneId.Entrance || !_settle.IsSettled)
                return;

            Spawn();
        }

        private void TickWaiting()
        {
            if (_zones.CurrentZone != ZoneId.Entrance || !_settle.IsSettled)
                return;

            if (_current.Dialogue != null)
            {
                if (!_dialogue.IsOpen)
                    TryStartDialogue();

                return;
            }

            _waitTimer -= Time.deltaTime;
            if (_waitTimer <= 0f)
                Leave();
        }

        private void Spawn()
        {
            var pool = _rig.Pool;
            var character = _queue.TryDequeue(out var queued) ? queued : _selector.Pick(pool);

            if (character == null)
            {
                _nextTimer = pool.NextDelay;
                return;
            }

            if (!_selector.IsEligible(character, pool))
            {
                _queue.Enqueue(character);
                _nextTimer = pool.NextDelay;
                return;
            }

            _current = character;
            _state = VisitorState.Appearing;
            _rig.Agent.Appear(character);
        }

        private void Leave()
        {
            _state = VisitorState.Leaving;
            _rig.Agent.Leave();
        }

        private void OnAppeared()
        {
            _state = VisitorState.Waiting;
            _waitTimer = _current.IdleDuration;
            TryStartDialogue();
        }

        private void OnDeparted()
        {
            _current = null;
            _state = VisitorState.Idle;
            _nextTimer = _rig.Pool.NextDelay;
        }

        private void OnStateChanged(GameState state)
        {
            _rig.Agent.SetPaused(state == GameState.Paused);

            if (state != GameState.GameOver)
                return;

            _pendingOrder = null;

            if (_state != VisitorState.Idle)
                Leave();
        }
        
        private void TryStartDialogue()
        {
            if (_current.Dialogue == null || _dialogue.IsOpen)
                return;

            if (_zones.CurrentZone != ZoneId.Entrance || !_settle.IsSettled)
                return;

            _dialogue.Open(_current, _current.Dialogue);
        }

        private void OnDialogueClosed()
        {
            if (_pendingOrder != null)
            {
                _orders.Issue(_pendingOrder);
                _pendingOrder = null;
            }

            if (_state == VisitorState.Waiting)
                Leave();
        }

        private void OnEffect(DialogueEffect effect)
        {
            if (effect == DialogueEffect.IssueOrder)
                _pendingOrder = _current.Order;
            else if (effect == DialogueEffect.EndVisit)
                _dialogue.Close();
        }

        private enum VisitorState
        {
            Idle,
            Appearing,
            Waiting,
            Leaving
        }
    }
}
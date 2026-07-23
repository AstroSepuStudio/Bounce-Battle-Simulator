using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace UnityEngine.UI
{
    [AddComponentMenu("UI/Hold Button", 31)]
    public class HoldButton : Button, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [Serializable]
        public class ButtonHeldEvent : UnityEvent { }

        [Header("Hold Settings")]
        [SerializeField] float _HoldDuration = 1.0f;

        [FormerlySerializedAs("onHold")]
        [SerializeField]
        ButtonHeldEvent _OnHold = new();

        bool _IsHolding = false;
        float _Timer = 0f;
        bool _HoldTriggered = false;

        protected HoldButton()
        { }

        public float HoldDuration
        {
            get { return _HoldDuration; }
            set { _HoldDuration = value; }
        }

        public ButtonHeldEvent OnHold
        {
            get { return _OnHold; }
            set { _OnHold = value; }
        }

        protected virtual void Update()
        {
            if (!_IsHolding || _HoldTriggered)
                return;

            _Timer += Time.deltaTime;
            if (_Timer >= _HoldDuration)
            {
                TriggerHold();
            }
        }

        private void TriggerHold()
        {
            _HoldTriggered = true;
            _IsHolding = false;

            if (!IsActive() || !IsInteractable())
                return;

            UISystemProfilerApi.AddMarker("HoldButton.onHold", this);
            _OnHold.Invoke();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);

            if (eventData.button != PointerEventData.InputButton.Left)
                return;

            if (!IsActive() || !IsInteractable())
                return;

            _IsHolding = true;
            _HoldTriggered = false;
            _Timer = 0f;
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            ResetHoldState();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            ResetHoldState();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            ResetHoldState();
        }

        private void ResetHoldState()
        {
            _IsHolding = false;
            _Timer = 0f;
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (_HoldTriggered)
            {
                _HoldTriggered = false;
                return;
            }

            base.OnPointerClick(eventData);
        }
    }
}

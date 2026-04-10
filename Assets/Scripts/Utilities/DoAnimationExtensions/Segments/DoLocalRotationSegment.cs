using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using InkosTools.Animations.Segments;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DoAnimationExtensions.Segments {
    public class DoLocalRotationSegment : DoAnimationSegment {
        [SerializeField, HorizontalGroup(_DELAY_GROUP), HideLabel, SuffixLabel(_TARGET_LABEL, true), EnableIf(nameof(isEnableSegment))]
        private Transform _target;
        
        [SerializeField, HorizontalGroup(_INIT_GROUP, 22), HideLabel, EnableIf(nameof(isEnableSegment))]
        private bool _isEnableInit = true;
        
        [SerializeField, HorizontalGroup(_INIT_GROUP), LabelWidth(195), EnableIf("@" + nameof(_isEnableInit) + " && " + nameof(isEnableSegment))]
        private Vector3 _initRotation;
        
        [SerializeField, HorizontalGroup(_START_GROUP, 22), HideLabel, EnableIf(nameof(isEnableSegment))]
        private bool _isEnableStart = true;
        
        [SerializeField, HorizontalGroup(_START_GROUP), LabelWidth(195), EnableIf("@" + nameof(_isEnableStart) + " && " + nameof(isEnableSegment))]
        private Vector3 _startRotation;
        
        [SerializeField, FoldoutGroup(_PARAMETERS_GROUP), EnableIf(nameof(isEnableSegment))]
        private Vector3 _endRotation;
        
        private Transform _activeTarget;
        
        public override void Kill(bool complete) => _activeTarget.DOKill(complete);
        
        protected override bool ToInit() {
            if (_target == null) {
                return false;
            }
            
            InitTarget(_target);
            return true;
        }
        
        protected override bool ToInit(Transform target) {
            if (target == null) {
                return false;
            }
            
            InitTarget(target);
            return true;
        }
        
        protected override Tween GetTween() {
            TweenerCore<Quaternion, Vector3, QuaternionOptions> tween = _activeTarget.DOLocalRotate(_endRotation, _duration);
            
            if (_isEnableStart) {
                tween.From(_startRotation, false);
            }
            
            return tween;
        }
        
        private void InitTarget(Transform target) {
            if (_isEnableInit) {
                target.localRotation = Quaternion.Euler(_initRotation);   
            }
            
            if (_isReset) {
                target.DOKill(false);
            }
            
            _activeTarget = target;
        }
        
        protected override object CreateClone() {
            DoLocalRotationSegment segment = new DoLocalRotationSegment();
            
            segment._target = _target;
            segment._isEnableInit = _isEnableInit;
            segment._initRotation = _initRotation;
            segment._isEnableStart = _isEnableStart;
            segment._startRotation = _startRotation;
            segment._endRotation = _endRotation;
            
            return segment;
        }
        
    #if UNITY_EDITOR
        public override bool IsValid() => _target != null;
    #endif
        
        public override string ToString() => GetLabel(_target);
    }
}
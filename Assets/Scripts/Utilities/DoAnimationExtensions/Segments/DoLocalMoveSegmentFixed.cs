using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using InkosTools.Animations.Segments;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DoAnimationExtensions.Segments {
    public class DoLocalMoveSegmentFixed: DoAnimationSegment {
        [SerializeField, HorizontalGroup(_DELAY_GROUP), HideLabel, SuffixLabel(_TARGET_LABEL, true), EnableIf(nameof(isEnableSegment))]
        private Transform _target;
        
        [SerializeField, HorizontalGroup(_INIT_GROUP, 22), HideLabel, EnableIf(nameof(isEnableSegment))]
        private bool _isEnableInit = true;
        
        [SerializeField, HorizontalGroup(_INIT_GROUP), LabelWidth(195), EnableIf("@" + nameof(_isEnableInit) + " && " + nameof(isEnableSegment))]
        private Vector3 _initPosition;
        
        [SerializeField, HorizontalGroup(_START_GROUP, 22), HideLabel, EnableIf(nameof(isEnableSegment))]
        private bool _isEnableStart = true;
        
        [SerializeField, HorizontalGroup(_START_GROUP), LabelWidth(195), EnableIf("@" + nameof(_isEnableStart) + " && " + nameof(isEnableSegment))]
        private Vector3 _startPosition;
        
        [SerializeField, FoldoutGroup(_PARAMETERS_GROUP), EnableIf(nameof(isEnableSegment))]
        private Vector3 _endPosition;
        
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
            TweenerCore<Vector3, Vector3, VectorOptions> tween = _activeTarget.DOLocalMove(_endPosition, _duration);
            
            if (_isEnableStart) {
                tween.From(_startPosition, false);
            }
            
            return tween;
        }
        
        private void InitTarget(Transform target) {
            if (_isEnableInit) {
                target.localPosition = _initPosition;   
            }
            
            if (_isReset) {
                target.DOKill(false);
            }
            
            _activeTarget = target;
        }
        
        protected override object CreateClone() {
            DoLocalMoveSegmentFixed segment = new DoLocalMoveSegmentFixed();
            
            segment._target = _target;
            segment._isEnableInit = _isEnableInit;
            segment._initPosition = _initPosition;
            segment._isEnableStart = _isEnableStart;
            segment._startPosition = _startPosition;
            segment._endPosition = _endPosition;
            
            return segment;
        }
        
    #if UNITY_EDITOR
        public override bool IsValid() => _target != null;
    #endif
        
        public override string ToString() => GetLabel(_target);
    }
}
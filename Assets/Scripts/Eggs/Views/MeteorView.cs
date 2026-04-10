using System.Collections.Generic;
using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine;
using Utilities;

namespace Eggs {
    public class MeteorView : MonoBehaviour {
        public float speed;
        public Vector3 direction;
        public int damage;
        public float hitRange;
        public ParticleSystem hitParticle;
        
        private bool _isHit;
        private Vector3 _targetPosition;
        private DependencyPool<NestModel> _nests;
        private SoundsParameters _soundsParameters;
        
        public void Construct(Vector3 targetPosition) {
            _targetPosition = targetPosition;
            ProjectContext.data.Get(out _nests);
            ProjectContext.data.Get(out _soundsParameters);
        }
        
        public void Update() {
            if (_isHit) {
                return;
            }
            
            Vector3 position = Vector3.MoveTowards(transform.position, _targetPosition, speed * Time.unscaledDeltaTime);
            transform.position = position;
            
            if (Vector3.Distance(position, _targetPosition) < 0.1f) {
                Hit();
            }
        }
        
        private void Hit() {
            _isHit = true;
            
            List<NestModel> nests = _nests.GetNestsWithEggsInScaledRadius(transform.position, hitRange);
            
            for (int i = 0; i < nests.Count; i++) {
                if (nests[i].egg.value == null) {
                    continue;
                }
                
                if (nests[i].egg.value.currentHealth == 0) {
                    continue;
                }
                
                nests[i].egg.value.currentHealth.SubtractValueLimit(damage);
            }
            
            ParticleSystem particle = Instantiate(hitParticle, transform.position, Quaternion.identity);
            particle.Play();
            Destroy(particle.gameObject, 5f);
            
            SoundService.Instance.PlaySound(_soundsParameters.meteorImpact);
            gameObject.SetActive(false);
            Destroy(gameObject);
            
        }
    }
}
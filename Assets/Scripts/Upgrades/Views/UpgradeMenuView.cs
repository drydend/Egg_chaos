using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyReactive;
using TinyServices.Windows;
using TinyUtilities;
using UnityEngine;
using Upgrades.Models;

namespace Upgrades.Views {
    public class UpgradeMenuView : WindowBehavior, IApplyResolving {
        [field: SerializeField]
        public WindowComponentBehaviour[] components;
        
        [field: SerializeField]
        public UpgradeCellView[] cells;
        
        [field: SerializeField]
        public UpgradeEdgeView[] edges;
        
        private UpgradesModel _ugprades;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _ugprades);
            
            Connect(components);
            
            for (int cellId = 0; cellId < _ugprades.upgrades.Length; cellId++) {
                cells[cellId].Construct(_ugprades.upgrades[cellId]);
                Connect(cells[cellId]);
            }
            
            for (int edgeId = 0; edgeId < _ugprades.edges.Length; edgeId++) {
                edges[edgeId].Construct(_ugprades.edges[edgeId]);
                Connect(edges[edgeId]);
            }
        }
        
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            cells = GetComponentsInChildren<UpgradeCellView>();
            edges = GetComponentsInChildren<UpgradeEdgeView>();
            base.Reset();
        }
    #endif
    }
}
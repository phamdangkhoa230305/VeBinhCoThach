using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Integration
{
    public sealed class CloudSceneEntry : MonoBehaviour
    {
        [SerializeField] private ProjectCatalog _catalog;
        public void Configure(ProjectCatalog catalog) => _catalog = catalog;
        private void Awake() => CloudCampaignSync.Ensure(_catalog);
    }
}

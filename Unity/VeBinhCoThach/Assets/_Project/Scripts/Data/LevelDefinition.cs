using System;
using UnityEngine;

namespace VeBinhCoThach.Data
{
    [Serializable] public sealed class RouteData { public Vector2[] points; }
    [CreateAssetMenu(menuName = "Ve Binh/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _background;
        [SerializeField] private Material _mapSpriteMaterial;
        [SerializeField] private Material _mapUiMaterial;
        [SerializeField] private Vector2[] _pads;
        [SerializeField] private RouteData[] _routes;
        [SerializeField] private int _gateCount;
        public string Id=>_id;
        public string DisplayName=>_displayName;
        public Sprite Background=>_background;
        public Material MapSpriteMaterial=>_mapSpriteMaterial;
        public Material MapUiMaterial=>_mapUiMaterial;
        public void ConfigureMapPalette(Material spriteMaterial, Material uiMaterial)
        { _mapSpriteMaterial=spriteMaterial; _mapUiMaterial=uiMaterial; }
        public Vector2[] Pads=>_pads;
        public RouteData[] Routes=>_routes;
        public int GateCount=>_gateCount;
        public static Vector3 MapToWorld(Vector2 point)=>new Vector3((point.x-.5f)*32f,(.5f-point.y)*16f,0);
        public void Configure(string id,string displayName,Sprite background,Vector2[] pads,RouteData[] routes,int gates)
        { _id=id; _displayName=displayName; _background=background; _pads=pads; _routes=routes; _gateCount=gates; }
    }
}

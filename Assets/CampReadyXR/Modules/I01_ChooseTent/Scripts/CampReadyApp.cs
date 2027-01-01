using System;using UnityEngine;
public sealed class CampReadyApp:MonoBehaviour{
 public enum Route{Camping,Assembly} public enum Page{Main,Product}
 [Serializable]public struct Selection{public string productId,colorId,route;} public event Action<Selection> ProductSelected;public Selection LastSelection{get;private set;}
 public CampReadyProduct[] catalog;public Renderer[] preview;CampReadyView view;string colorId;
 public CampReadyProduct[] Products=>catalog;public CampReadyProduct Selected{get;private set;}public CampReadyProduct.Colorway CurrentColor=>Selected?Selected.FindColor(colorId):null;public Page CurrentPage{get;private set;}public Route CurrentRoute{get;private set;}
 void Start(){Selected=catalog[0];view=new CampReadyView(this);Refresh();}
 void LateUpdate(){view?.Layout(true,Camera.main,new Pose(new Vector3(-.55f,1.45f,1.8f),Quaternion.identity));}
 public bool CanContinue(CampReadyProduct p)=>p&&p.productReady;
 public void OpenRoute(Route r){CurrentRoute=r;CurrentPage=Page.Product;Refresh();}public void SwitchRoute()=>OpenRoute(CurrentRoute==Route.Camping?Route.Assembly:Route.Camping);public void MainMenu(){CurrentPage=Page.Main;Refresh();}public void Back()=>MainMenu();public void Exit()=>Application.Quit();
 public void Select(CampReadyProduct p){if(!CanContinue(p))return;Selected=p;colorId=null;Refresh();}public void ChooseColor(string id){colorId=id;Refresh();}
 public void Continue(){LastSelection=new Selection{productId=Selected.id,colorId=CurrentColor.id,route=CurrentRoute.ToString()};ProductSelected?.Invoke(LastSelection);view.ShowSelection("Selected: "+Selected.displayName+" / "+CurrentColor.label);Debug.Log("PRODUCT_SELECTION "+JsonUtility.ToJson(LastSelection));}
 void Refresh(){view?.Present();var appearance=GetComponent<I01TentAppearance>();if(appearance)appearance.Apply(CurrentColor);else if(preview!=null&&CurrentColor!=null)foreach(var x in preview)x.material.color=CurrentColor.swatch;}void OnDestroy(){view?.Dispose();}}

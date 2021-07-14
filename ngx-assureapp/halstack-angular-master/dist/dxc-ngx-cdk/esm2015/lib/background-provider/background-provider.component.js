import { Component, Input, Inject } from "@angular/core";
import { BackgroundProviderService } from "./service/background-provider.service";
import { TinyColor } from '@ctrl/tinycolor';
export class BackgroundProvider {
    constructor(bgProviderService) {
        this.bgProviderService = bgProviderService;
    }
    ngOnInit() {
        if (this.color) {
            this.setType();
        }
    }
    setType() {
        const colorType = this.checkColorType(this.color);
        debugger;
        this.bgProviderService.changeBackgroundColor(colorType);
    }
    checkColorType(color) {
        const colorInstance = new TinyColor(color);
        return colorInstance.isDark() ? 'dark' : 'light';
    }
}
BackgroundProvider.decorators = [
    { type: Component, args: [{
                selector: "background-provider",
                template: "<div><ng-content></ng-content></div>",
                providers: [{ provide: "bgService", useClass: BackgroundProviderService }]
            },] }
];
BackgroundProvider.ctorParameters = () => [
    { type: BackgroundProviderService, decorators: [{ type: Inject, args: ["bgService",] }] }
];
BackgroundProvider.propDecorators = {
    color: [{ type: Input }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFja2dyb3VuZC1wcm92aWRlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2JhY2tncm91bmQtcHJvdmlkZXIvYmFja2dyb3VuZC1wcm92aWRlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBR0wsTUFBTSxFQUNQLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQVEsRUFBRSx5QkFBeUIsRUFBQyxNQUFPLHVDQUF1QyxDQUFDO0FBQ25GLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQVE1QyxNQUFNLE9BQU8sa0JBQWtCO0lBSTdCLFlBQzhCLGlCQUE0QztRQUE1QyxzQkFBaUIsR0FBakIsaUJBQWlCLENBQTJCO0lBQ3ZFLENBQUM7SUFFSCxRQUFRO1FBQ04sSUFBSSxJQUFJLENBQUMsS0FBSyxFQUFDO1lBQ2QsSUFBSSxDQUFDLE9BQU8sRUFBRSxDQUFDO1NBQ2Y7SUFFSixDQUFDO0lBRU8sT0FBTztRQUNiLE1BQU0sU0FBUyxHQUFHLElBQUksQ0FBQyxjQUFjLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFFO1FBQ25ELFFBQVEsQ0FBQztRQUNULElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxxQkFBcUIsQ0FBQyxTQUFTLENBQUMsQ0FBQztJQUMxRCxDQUFDO0lBRU8sY0FBYyxDQUFDLEtBQVk7UUFDakMsTUFBTSxhQUFhLEdBQUcsSUFBSSxTQUFTLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDM0MsT0FBTyxhQUFhLENBQUMsTUFBTSxFQUFFLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsT0FBTyxDQUFDO0lBQ25ELENBQUM7OztZQTlCRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHFCQUFxQjtnQkFDL0IsUUFBUSxFQUFFLHNDQUFzQztnQkFDaEQsU0FBUyxFQUFFLENBQUMsRUFBRSxPQUFPLEVBQUUsV0FBVyxFQUFFLFFBQVEsRUFBRSx5QkFBeUIsRUFBRSxDQUFDO2FBRTNFOzs7WUFSUyx5QkFBeUIsdUJBYzlCLE1BQU0sU0FBQyxXQUFXOzs7b0JBSnBCLEtBQUsiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdCxcclxuICBJbmplY3Rpb25Ub2tlbixcclxuICBJbmplY3RcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgIHvCoEJhY2tncm91bmRQcm92aWRlclNlcnZpY2V9ICBmcm9tIFwiLi9zZXJ2aWNlL2JhY2tncm91bmQtcHJvdmlkZXIuc2VydmljZVwiO1xyXG5pbXBvcnQgeyBUaW55Q29sb3IgfSBmcm9tICdAY3RybC90aW55Y29sb3InO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiYmFja2dyb3VuZC1wcm92aWRlclwiLFxyXG4gIHRlbXBsYXRlOiBcIjxkaXY+PG5nLWNvbnRlbnQ+PC9uZy1jb250ZW50PjwvZGl2PlwiLFxyXG4gIHByb3ZpZGVyczogW3sgcHJvdmlkZTogXCJiZ1NlcnZpY2VcIiwgdXNlQ2xhc3M6IEJhY2tncm91bmRQcm92aWRlclNlcnZpY2UgfV1cclxuXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBCYWNrZ3JvdW5kUHJvdmlkZXIgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGNvbG9yOiBzdHJpbmc7XHJcblxyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIEBJbmplY3QoXCJiZ1NlcnZpY2VcIikgcHVibGljIGJnUHJvdmlkZXJTZXJ2aWNlOiBCYWNrZ3JvdW5kUHJvdmlkZXJTZXJ2aWNlXHJcbiAgKSB7fVxyXG5cclxuICAgbmdPbkluaXQoKSB7XHJcbiAgICAgaWYgKHRoaXMuY29sb3Ipe1xyXG4gICAgICB0aGlzLnNldFR5cGUoKTtcclxuICAgICB9XHJcblxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRUeXBlKCkge1xyXG4gICAgY29uc3QgY29sb3JUeXBlID0gdGhpcy5jaGVja0NvbG9yVHlwZSh0aGlzLmNvbG9yKSA7XHJcbiAgICBkZWJ1Z2dlcjtcclxuICAgIHRoaXMuYmdQcm92aWRlclNlcnZpY2UuY2hhbmdlQmFja2dyb3VuZENvbG9yKGNvbG9yVHlwZSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNoZWNrQ29sb3JUeXBlKGNvbG9yOnN0cmluZyk6c3RyaW5ne1xyXG4gICAgY29uc3QgY29sb3JJbnN0YW5jZSA9IG5ldyBUaW55Q29sb3IoY29sb3IpO1xyXG4gICAgcmV0dXJuIGNvbG9ySW5zdGFuY2UuaXNEYXJrKCkgPyAnZGFyaycgOiAnbGlnaHQnO1xyXG4gIH1cclxuXHJcblxyXG59XHJcbiJdfQ==
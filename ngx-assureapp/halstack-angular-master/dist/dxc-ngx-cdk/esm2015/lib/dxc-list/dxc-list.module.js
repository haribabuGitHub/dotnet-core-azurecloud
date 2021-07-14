import { ScrollService } from './../services/scroll.service';
import { RouterModule } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { DxcSortModule } from '../directives/pipes/sort/dxc-sort.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcListComponent } from './dxc-list.component';
import { MatTooltipModule } from '@angular/material/tooltip';
export class DxcListModule {
    static forRoot() {
        return {
            ngModule: DxcListModule
        };
    }
}
DxcListModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcListComponent],
                imports: [
                    CommonModule,
                    RouterModule,
                    MatIconModule,
                    DxcSortModule,
                    MatTooltipModule
                ],
                providers: [ScrollService],
                exports: [DxcListComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpc3QubW9kdWxlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtbGlzdC9keGMtbGlzdC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDhCQUE4QixDQUFDO0FBQzdELE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDdkQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDBDQUEwQyxDQUFDO0FBQ3pFLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBYTdELE1BQU0sT0FBTyxhQUFhO0lBQ3hCLE1BQU0sQ0FBQyxPQUFPO1FBQ1osT0FBTztZQUNMLFFBQVEsRUFBRSxhQUFhO1NBQ3hCLENBQUM7SUFDSixDQUFDOzs7WUFqQkYsUUFBUSxTQUFDO2dCQUNSLFlBQVksRUFBRSxDQUFDLGdCQUFnQixDQUFDO2dCQUNoQyxPQUFPLEVBQUU7b0JBQ1AsWUFBWTtvQkFDWixZQUFZO29CQUNaLGFBQWE7b0JBQ2IsYUFBYTtvQkFDYixnQkFBZ0I7aUJBQ2pCO2dCQUNELFNBQVMsRUFBRSxDQUFDLGFBQWEsQ0FBQztnQkFDMUIsT0FBTyxFQUFFLENBQUMsZ0JBQWdCLENBQUM7YUFDNUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTY3JvbGxTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zZXJ2aWNlcy9zY3JvbGwuc2VydmljZSc7XHJcbmltcG9ydCB7IFJvdXRlck1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL3JvdXRlcic7XHJcbmltcG9ydCB7IE1hdEljb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9tYXRlcmlhbC9pY29uJztcclxuaW1wb3J0IHsgRHhjU29ydE1vZHVsZSB9IGZyb20gJy4uL2RpcmVjdGl2ZXMvcGlwZXMvc29ydC9keGMtc29ydC5tb2R1bGUnO1xyXG5pbXBvcnQgeyBOZ01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xyXG5pbXBvcnQgeyBEeGNMaXN0Q29tcG9uZW50IH0gZnJvbSAnLi9keGMtbGlzdC5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBNYXRUb29sdGlwTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvdG9vbHRpcCc7XHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjTGlzdENvbXBvbmVudF0sXHJcbiAgaW1wb3J0czogW1xyXG4gICAgQ29tbW9uTW9kdWxlLFxyXG4gICAgUm91dGVyTW9kdWxlLFxyXG4gICAgTWF0SWNvbk1vZHVsZSxcclxuICAgIER4Y1NvcnRNb2R1bGUsXHJcbiAgICBNYXRUb29sdGlwTW9kdWxlXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtTY3JvbGxTZXJ2aWNlXSxcclxuICBleHBvcnRzOiBbRHhjTGlzdENvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0xpc3RNb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCkge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IER4Y0xpc3RNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==
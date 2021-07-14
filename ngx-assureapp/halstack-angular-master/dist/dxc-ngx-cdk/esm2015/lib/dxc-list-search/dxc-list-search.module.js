import { DxcInputTextModule } from './../dxc-text-input/dxc-input-text.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcListSearchComponent } from './dxc-list-search.component';
export class DxcListSearchModule {
    static forRoot() {
        return {
            ngModule: DxcListSearchModule
        };
    }
}
DxcListSearchModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    DxcInputTextModule
                ],
                declarations: [DxcListSearchComponent],
                exports: [DxcListSearchComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpc3Qtc2VhcmNoLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWxpc3Qtc2VhcmNoL2R4Yy1saXN0LXNlYXJjaC5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGtCQUFrQixFQUFFLE1BQU0sMkNBQTJDLENBQUM7QUFDL0UsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUN6QyxPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDL0MsT0FBTyxFQUFFLHNCQUFzQixFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFVckUsTUFBTSxPQUFPLG1CQUFtQjtJQUM5QixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsbUJBQW1CO1NBQzlCLENBQUM7SUFDSixDQUFDOzs7WUFiRixRQUFRLFNBQUM7Z0JBQ1IsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osa0JBQWtCO2lCQUNuQjtnQkFDRCxZQUFZLEVBQUUsQ0FBQyxzQkFBc0IsQ0FBQztnQkFDdEMsT0FBTyxFQUFFLENBQUMsc0JBQXNCLENBQUM7YUFDbEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEeGNJbnB1dFRleHRNb2R1bGUgfSBmcm9tICcuLy4uL2R4Yy10ZXh0LWlucHV0L2R4Yy1pbnB1dC10ZXh0Lm1vZHVsZSc7XHJcbmltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XHJcbmltcG9ydCB7IER4Y0xpc3RTZWFyY2hDb21wb25lbnQgfSBmcm9tICcuL2R4Yy1saXN0LXNlYXJjaC5jb21wb25lbnQnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBEeGNJbnB1dFRleHRNb2R1bGVcclxuICBdLFxyXG4gIGRlY2xhcmF0aW9uczogW0R4Y0xpc3RTZWFyY2hDb21wb25lbnRdLFxyXG4gIGV4cG9ydHM6IFtEeGNMaXN0U2VhcmNoQ29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTGlzdFNlYXJjaE1vZHVsZSB7XHJcbiAgc3RhdGljIGZvclJvb3QoKSB7XHJcbiAgICByZXR1cm4ge1xyXG4gICAgICBuZ01vZHVsZTogRHhjTGlzdFNlYXJjaE1vZHVsZVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19
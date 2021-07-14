import { DxcCodeEditorService } from './dxc-code-editor.service';
import { FormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcCodeEditorComponent } from './dxc-code-editor.component';
import { CodemirrorModule } from '@ctrl/ngx-codemirror';
import 'codemirror/mode/vb/vb';
import 'codemirror/mode/clike/clike';
import 'codemirror/addon/hint/show-hint';
import 'codemirror/addon/hint/css-hint';
export class DxcCodeEditorModule {
    static forRoot() {
        return {
            ngModule: DxcCodeEditorModule
        };
    }
}
DxcCodeEditorModule.decorators = [
    { type: NgModule, args: [{
                imports: [
                    CommonModule,
                    FormsModule,
                    CodemirrorModule
                ],
                declarations: [DxcCodeEditorComponent],
                exports: [DxcCodeEditorComponent],
                providers: [DxcCodeEditorService]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNvZGUtZWRpdG9yLm1vZHVsZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWNvZGUtZWRpdG9yL2R4Yy1jb2RlLWVkaXRvci5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDakUsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQzdDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxzQkFBc0IsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQ3JFLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNCQUFzQixDQUFDO0FBRXhELE9BQU8sdUJBQXVCLENBQUM7QUFDL0IsT0FBTyw2QkFBNkIsQ0FBQztBQUNyQyxPQUFPLGlDQUFpQyxDQUFDO0FBQ3pDLE9BQU8sZ0NBQWdDLENBQUM7QUFZeEMsTUFBTSxPQUFPLG1CQUFtQjtJQUM5QixNQUFNLENBQUMsT0FBTztRQUNaLE9BQU87WUFDTCxRQUFRLEVBQUUsbUJBQW1CO1NBQzlCLENBQUM7SUFDSixDQUFDOzs7WUFmRixRQUFRLFNBQUM7Z0JBQ1IsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osV0FBVztvQkFDWCxnQkFBZ0I7aUJBQ2pCO2dCQUNELFlBQVksRUFBRSxDQUFDLHNCQUFzQixDQUFDO2dCQUN0QyxPQUFPLEVBQUUsQ0FBQyxzQkFBc0IsQ0FBQztnQkFDakMsU0FBUyxFQUFFLENBQUMsb0JBQW9CLENBQUM7YUFDbEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEeGNDb2RlRWRpdG9yU2VydmljZSB9IGZyb20gJy4vZHhjLWNvZGUtZWRpdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBGb3Jtc01vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgRHhjQ29kZUVkaXRvckNvbXBvbmVudCB9IGZyb20gJy4vZHhjLWNvZGUtZWRpdG9yLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IENvZGVtaXJyb3JNb2R1bGUgfSBmcm9tICdAY3RybC9uZ3gtY29kZW1pcnJvcic7XHJcblxyXG5pbXBvcnQgJ2NvZGVtaXJyb3IvbW9kZS92Yi92Yic7XHJcbmltcG9ydCAnY29kZW1pcnJvci9tb2RlL2NsaWtlL2NsaWtlJztcclxuaW1wb3J0ICdjb2RlbWlycm9yL2FkZG9uL2hpbnQvc2hvdy1oaW50JztcclxuaW1wb3J0ICdjb2RlbWlycm9yL2FkZG9uL2hpbnQvY3NzLWhpbnQnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBGb3Jtc01vZHVsZSxcclxuICAgIENvZGVtaXJyb3JNb2R1bGVcclxuICBdLFxyXG4gIGRlY2xhcmF0aW9uczogW0R4Y0NvZGVFZGl0b3JDb21wb25lbnRdLFxyXG4gIGV4cG9ydHM6IFtEeGNDb2RlRWRpdG9yQ29tcG9uZW50XSxcclxuICBwcm92aWRlcnM6IFtEeGNDb2RlRWRpdG9yU2VydmljZV1cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NvZGVFZGl0b3JNb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCkge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IER4Y0NvZGVFZGl0b3JNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==
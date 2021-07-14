import { SCREEN_SIZE } from './../services/sizedetector/dxc-size-detector.enum';
import { DxcResizeService } from './../services/sizedetector/dxc-size-detector.service';
import { DxcSizeDetectorComponent } from './dxc-size-detector.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
export class DxcSizeDetectorModule {
    static forRoot() {
        return {
            ngModule: DxcSizeDetectorModule,
            providers: [DxcResizeService, SCREEN_SIZE]
        };
    }
}
DxcSizeDetectorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [DxcSizeDetectorComponent],
                imports: [
                    CommonModule
                ],
                exports: [DxcSizeDetectorComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNpemUtZGV0ZWN0b3IubW9kdWxlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2l6ZS1kZXRlY3Rvci9keGMtc2l6ZS1kZXRlY3Rvci5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFdBQVcsRUFBRSxNQUFNLG1EQUFtRCxDQUFDO0FBQ2hGLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLHNEQUFzRCxDQUFDO0FBQ3hGLE9BQU8sRUFBRSx3QkFBd0IsRUFBRSxNQUFNLCtCQUErQixDQUFDO0FBQ3pFLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekMsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBUy9DLE1BQU0sT0FBTyxxQkFBcUI7SUFDaEMsTUFBTSxDQUFDLE9BQU87UUFDWixPQUFPO1lBQ0wsUUFBUSxFQUFFLHFCQUFxQjtZQUMvQixTQUFTLEVBQUUsQ0FBQyxnQkFBZ0IsRUFBRSxXQUFXLENBQUM7U0FDM0MsQ0FBQztJQUNKLENBQUM7OztZQWJGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyx3QkFBd0IsQ0FBQztnQkFDeEMsT0FBTyxFQUFFO29CQUNQLFlBQVk7aUJBQ2I7Z0JBQ0MsT0FBTyxFQUFFLENBQUMsd0JBQXdCLENBQUM7YUFDdEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBTQ1JFRU5fU0laRSB9IGZyb20gJy4vLi4vc2VydmljZXMvc2l6ZWRldGVjdG9yL2R4Yy1zaXplLWRldGVjdG9yLmVudW0nO1xyXG5pbXBvcnQgeyBEeGNSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zZXJ2aWNlcy9zaXplZGV0ZWN0b3IvZHhjLXNpemUtZGV0ZWN0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IER4Y1NpemVEZXRlY3RvckNvbXBvbmVudCB9IGZyb20gJy4vZHhjLXNpemUtZGV0ZWN0b3IuY29tcG9uZW50JztcclxuaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuXHJcbkBOZ01vZHVsZSh7XHJcbiAgZGVjbGFyYXRpb25zOiBbRHhjU2l6ZURldGVjdG9yQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGVcclxuICBdXHJcbiAgLCBleHBvcnRzOiBbRHhjU2l6ZURldGVjdG9yQ29tcG9uZW50XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2l6ZURldGVjdG9yTW9kdWxlIHtcclxuICBzdGF0aWMgZm9yUm9vdCgpIHtcclxuICAgIHJldHVybiB7XHJcbiAgICAgIG5nTW9kdWxlOiBEeGNTaXplRGV0ZWN0b3JNb2R1bGUsXHJcbiAgICAgIHByb3ZpZGVyczogW0R4Y1Jlc2l6ZVNlcnZpY2UsIFNDUkVFTl9TSVpFXVxyXG4gICAgfTtcclxuICB9XHJcbn1cclxuIl19
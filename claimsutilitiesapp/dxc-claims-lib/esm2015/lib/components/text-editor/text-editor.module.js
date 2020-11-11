/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/text-editor/text-editor.module.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TextEditorComponent } from './text-editor.component';
import { FroalaEditorModule } from 'angular-froala-wysiwyg';
// import 'froala-editor/js/plugins/plugins.pkgd.min.js';
import 'froala-editor/js/plugins/align.min.js';
import 'froala-editor/js/plugins/char_counter.min.js';
import 'froala-editor/js/plugins/code_beautifier.min.js';
import 'froala-editor/js/plugins/code_view.min.js';
import 'froala-editor/js/plugins/colors.min.js';
import 'froala-editor/js/plugins/entities.min.js';
import 'froala-editor/js/plugins/font_family.min.js';
import 'froala-editor/js/plugins/font_size.min.js';
import 'froala-editor/js/plugins/fullscreen.min.js';
import 'froala-editor/js/plugins/inline_style.min.js';
import 'froala-editor/js/plugins/line_breaker.min.js';
import 'froala-editor/js/plugins/link.min.js';
import 'froala-editor/js/plugins/lists.min.js';
import 'froala-editor/js/plugins/paragraph_format.min.js';
import 'froala-editor/js/plugins/quote.min.js';
import 'froala-editor/js/plugins/save.min.js';
import 'froala-editor/js/plugins/table.min.js';
import 'froala-editor/js/plugins/url.min.js';
import 'froala-editor/js/plugins/word_paste.min.js';
export class TextEditorModule {
    /**
     * @return {?}
     */
    static forRoot() {
        return {
            ngModule: TextEditorModule
        };
    }
}
TextEditorModule.decorators = [
    { type: NgModule, args: [{
                declarations: [TextEditorComponent],
                imports: [
                    CommonModule,
                    FroalaEditorModule.forRoot()
                ],
                exports: [TextEditorComponent]
            },] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dC1lZGl0b3IubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0LWVkaXRvci90ZXh0LWVkaXRvci5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQzs7QUFFNUQsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8saURBQWlELENBQUM7QUFDekQsT0FBTywyQ0FBMkMsQ0FBQztBQUNuRCxPQUFPLHdDQUF3QyxDQUFDO0FBQ2hELE9BQU8sMENBQTBDLENBQUM7QUFDbEQsT0FBTyw2Q0FBNkMsQ0FBQztBQUNyRCxPQUFPLDJDQUEyQyxDQUFDO0FBQ25ELE9BQU8sNENBQTRDLENBQUM7QUFDcEQsT0FBTyw4Q0FBOEMsQ0FBQztBQUN0RCxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8sc0NBQXNDLENBQUM7QUFDOUMsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLGtEQUFrRCxDQUFDO0FBQzFELE9BQU8sdUNBQXVDLENBQUM7QUFDL0MsT0FBTyxzQ0FBc0MsQ0FBQztBQUM5QyxPQUFPLHVDQUF1QyxDQUFDO0FBQy9DLE9BQU8scUNBQXFDLENBQUM7QUFDN0MsT0FBTyw0Q0FBNEMsQ0FBQztBQVVwRCxNQUFNLE9BQU8sZ0JBQWdCOzs7O0lBQzNCLE1BQU0sQ0FBQyxPQUFPO1FBQ1osT0FBTztZQUNMLFFBQVEsRUFBRSxnQkFBZ0I7U0FDM0IsQ0FBQztJQUNKLENBQUM7OztZQWJGLFFBQVEsU0FBQztnQkFDUixZQUFZLEVBQUUsQ0FBQyxtQkFBbUIsQ0FBQztnQkFDbkMsT0FBTyxFQUFFO29CQUNQLFlBQVk7b0JBQ1osa0JBQWtCLENBQUMsT0FBTyxFQUFFO2lCQUM3QjtnQkFDRCxPQUFPLEVBQUUsQ0FBQyxtQkFBbUIsQ0FBQzthQUMvQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IE5nTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBDb21tb25Nb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb21tb24nO1xuaW1wb3J0IHsgVGV4dEVkaXRvckNvbXBvbmVudCB9IGZyb20gJy4vdGV4dC1lZGl0b3IuY29tcG9uZW50JztcbmltcG9ydCB7IEZyb2FsYUVkaXRvck1vZHVsZSB9IGZyb20gJ2FuZ3VsYXItZnJvYWxhLXd5c2l3eWcnO1xuLy8gaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvcGx1Z2lucy5wa2dkLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9hbGlnbi5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvY2hhcl9jb3VudGVyLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9jb2RlX2JlYXV0aWZpZXIubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2NvZGVfdmlldy5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvY29sb3JzLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9lbnRpdGllcy5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZm9udF9mYW1pbHkubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2ZvbnRfc2l6ZS5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZnVsbHNjcmVlbi5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvaW5saW5lX3N0eWxlLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9saW5lX2JyZWFrZXIubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2xpbmsubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2xpc3RzLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9wYXJhZ3JhcGhfZm9ybWF0Lm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9xdW90ZS5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvc2F2ZS5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvdGFibGUubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL3VybC5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvd29yZF9wYXN0ZS5taW4uanMnO1xuXG5ATmdNb2R1bGUoe1xuICBkZWNsYXJhdGlvbnM6IFtUZXh0RWRpdG9yQ29tcG9uZW50XSxcbiAgaW1wb3J0czogW1xuICAgIENvbW1vbk1vZHVsZSxcbiAgICBGcm9hbGFFZGl0b3JNb2R1bGUuZm9yUm9vdCgpXG4gIF0sXG4gIGV4cG9ydHM6IFtUZXh0RWRpdG9yQ29tcG9uZW50XVxufSlcbmV4cG9ydCBjbGFzcyBUZXh0RWRpdG9yTW9kdWxlIHtcbiAgc3RhdGljIGZvclJvb3QoKSB7XG4gICAgcmV0dXJuIHtcbiAgICAgIG5nTW9kdWxlOiBUZXh0RWRpdG9yTW9kdWxlXG4gICAgfTtcbiAgfVxufVxuIl19
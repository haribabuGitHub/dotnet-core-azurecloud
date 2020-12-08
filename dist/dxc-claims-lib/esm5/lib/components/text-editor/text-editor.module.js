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
var TextEditorModule = /** @class */ (function () {
    function TextEditorModule() {
    }
    /**
     * @return {?}
     */
    TextEditorModule.forRoot = /**
     * @return {?}
     */
    function () {
        return {
            ngModule: TextEditorModule
        };
    };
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
    return TextEditorModule;
}());
export { TextEditorModule };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dC1lZGl0b3IubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0LWVkaXRvci90ZXh0LWVkaXRvci5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQzs7QUFFNUQsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8saURBQWlELENBQUM7QUFDekQsT0FBTywyQ0FBMkMsQ0FBQztBQUNuRCxPQUFPLHdDQUF3QyxDQUFDO0FBQ2hELE9BQU8sMENBQTBDLENBQUM7QUFDbEQsT0FBTyw2Q0FBNkMsQ0FBQztBQUNyRCxPQUFPLDJDQUEyQyxDQUFDO0FBQ25ELE9BQU8sNENBQTRDLENBQUM7QUFDcEQsT0FBTyw4Q0FBOEMsQ0FBQztBQUN0RCxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8sc0NBQXNDLENBQUM7QUFDOUMsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLGtEQUFrRCxDQUFDO0FBQzFELE9BQU8sdUNBQXVDLENBQUM7QUFDL0MsT0FBTyxzQ0FBc0MsQ0FBQztBQUM5QyxPQUFPLHVDQUF1QyxDQUFDO0FBQy9DLE9BQU8scUNBQXFDLENBQUM7QUFDN0MsT0FBTyw0Q0FBNEMsQ0FBQztBQUVwRDtJQUFBO0lBY0EsQ0FBQzs7OztJQUxRLHdCQUFPOzs7SUFBZDtRQUNFLE9BQU87WUFDTCxRQUFRLEVBQUUsZ0JBQWdCO1NBQzNCLENBQUM7SUFDSixDQUFDOztnQkFiRixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsbUJBQW1CLENBQUM7b0JBQ25DLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGtCQUFrQixDQUFDLE9BQU8sRUFBRTtxQkFDN0I7b0JBQ0QsT0FBTyxFQUFFLENBQUMsbUJBQW1CLENBQUM7aUJBQy9COztJQU9ELHVCQUFDO0NBQUEsQUFkRCxJQWNDO1NBTlksZ0JBQWdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29tbW9uTW9kdWxlIH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uJztcclxuaW1wb3J0IHsgVGV4dEVkaXRvckNvbXBvbmVudCB9IGZyb20gJy4vdGV4dC1lZGl0b3IuY29tcG9uZW50JztcclxuaW1wb3J0IHsgRnJvYWxhRWRpdG9yTW9kdWxlIH0gZnJvbSAnYW5ndWxhci1mcm9hbGEtd3lzaXd5Zyc7XHJcbi8vIGltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL3BsdWdpbnMucGtnZC5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9hbGlnbi5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9jaGFyX2NvdW50ZXIubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvY29kZV9iZWF1dGlmaWVyLm1pbi5qcyc7XHJcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2NvZGVfdmlldy5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9jb2xvcnMubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZW50aXRpZXMubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZm9udF9mYW1pbHkubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZm9udF9zaXplLm1pbi5qcyc7XHJcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2Z1bGxzY3JlZW4ubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvaW5saW5lX3N0eWxlLm1pbi5qcyc7XHJcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2xpbmVfYnJlYWtlci5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9saW5rLm1pbi5qcyc7XHJcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2xpc3RzLm1pbi5qcyc7XHJcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL3BhcmFncmFwaF9mb3JtYXQubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvcXVvdGUubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvc2F2ZS5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy90YWJsZS5taW4uanMnO1xyXG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy91cmwubWluLmpzJztcclxuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvd29yZF9wYXN0ZS5taW4uanMnO1xyXG5cclxuQE5nTW9kdWxlKHtcclxuICBkZWNsYXJhdGlvbnM6IFtUZXh0RWRpdG9yQ29tcG9uZW50XSxcclxuICBpbXBvcnRzOiBbXHJcbiAgICBDb21tb25Nb2R1bGUsXHJcbiAgICBGcm9hbGFFZGl0b3JNb2R1bGUuZm9yUm9vdCgpXHJcbiAgXSxcclxuICBleHBvcnRzOiBbVGV4dEVkaXRvckNvbXBvbmVudF1cclxufSlcclxuZXhwb3J0IGNsYXNzIFRleHRFZGl0b3JNb2R1bGUge1xyXG4gIHN0YXRpYyBmb3JSb290KCkge1xyXG4gICAgcmV0dXJuIHtcclxuICAgICAgbmdNb2R1bGU6IFRleHRFZGl0b3JNb2R1bGVcclxuICAgIH07XHJcbiAgfVxyXG59XHJcbiJdfQ==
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dC1lZGl0b3IubW9kdWxlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0LWVkaXRvci90ZXh0LWVkaXRvci5tb2R1bGUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3pDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsa0JBQWtCLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQzs7QUFFNUQsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8saURBQWlELENBQUM7QUFDekQsT0FBTywyQ0FBMkMsQ0FBQztBQUNuRCxPQUFPLHdDQUF3QyxDQUFDO0FBQ2hELE9BQU8sMENBQTBDLENBQUM7QUFDbEQsT0FBTyw2Q0FBNkMsQ0FBQztBQUNyRCxPQUFPLDJDQUEyQyxDQUFDO0FBQ25ELE9BQU8sNENBQTRDLENBQUM7QUFDcEQsT0FBTyw4Q0FBOEMsQ0FBQztBQUN0RCxPQUFPLDhDQUE4QyxDQUFDO0FBQ3RELE9BQU8sc0NBQXNDLENBQUM7QUFDOUMsT0FBTyx1Q0FBdUMsQ0FBQztBQUMvQyxPQUFPLGtEQUFrRCxDQUFDO0FBQzFELE9BQU8sdUNBQXVDLENBQUM7QUFDL0MsT0FBTyxzQ0FBc0MsQ0FBQztBQUM5QyxPQUFPLHVDQUF1QyxDQUFDO0FBQy9DLE9BQU8scUNBQXFDLENBQUM7QUFDN0MsT0FBTyw0Q0FBNEMsQ0FBQztBQUVwRDtJQUFBO0lBY0EsQ0FBQzs7OztJQUxRLHdCQUFPOzs7SUFBZDtRQUNFLE9BQU87WUFDTCxRQUFRLEVBQUUsZ0JBQWdCO1NBQzNCLENBQUM7SUFDSixDQUFDOztnQkFiRixRQUFRLFNBQUM7b0JBQ1IsWUFBWSxFQUFFLENBQUMsbUJBQW1CLENBQUM7b0JBQ25DLE9BQU8sRUFBRTt3QkFDUCxZQUFZO3dCQUNaLGtCQUFrQixDQUFDLE9BQU8sRUFBRTtxQkFDN0I7b0JBQ0QsT0FBTyxFQUFFLENBQUMsbUJBQW1CLENBQUM7aUJBQy9COztJQU9ELHVCQUFDO0NBQUEsQUFkRCxJQWNDO1NBTlksZ0JBQWdCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgTmdNb2R1bGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IENvbW1vbk1vZHVsZSB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbic7XG5pbXBvcnQgeyBUZXh0RWRpdG9yQ29tcG9uZW50IH0gZnJvbSAnLi90ZXh0LWVkaXRvci5jb21wb25lbnQnO1xuaW1wb3J0IHsgRnJvYWxhRWRpdG9yTW9kdWxlIH0gZnJvbSAnYW5ndWxhci1mcm9hbGEtd3lzaXd5Zyc7XG4vLyBpbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9wbHVnaW5zLnBrZ2QubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2FsaWduLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9jaGFyX2NvdW50ZXIubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2NvZGVfYmVhdXRpZmllci5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvY29kZV92aWV3Lm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9jb2xvcnMubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2VudGl0aWVzLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9mb250X2ZhbWlseS5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvZm9udF9zaXplLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9mdWxsc2NyZWVuLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9pbmxpbmVfc3R5bGUubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL2xpbmVfYnJlYWtlci5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvbGluay5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvbGlzdHMubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL3BhcmFncmFwaF9mb3JtYXQubWluLmpzJztcbmltcG9ydCAnZnJvYWxhLWVkaXRvci9qcy9wbHVnaW5zL3F1b3RlLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy9zYXZlLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy90YWJsZS5taW4uanMnO1xuaW1wb3J0ICdmcm9hbGEtZWRpdG9yL2pzL3BsdWdpbnMvdXJsLm1pbi5qcyc7XG5pbXBvcnQgJ2Zyb2FsYS1lZGl0b3IvanMvcGx1Z2lucy93b3JkX3Bhc3RlLm1pbi5qcyc7XG5cbkBOZ01vZHVsZSh7XG4gIGRlY2xhcmF0aW9uczogW1RleHRFZGl0b3JDb21wb25lbnRdLFxuICBpbXBvcnRzOiBbXG4gICAgQ29tbW9uTW9kdWxlLFxuICAgIEZyb2FsYUVkaXRvck1vZHVsZS5mb3JSb290KClcbiAgXSxcbiAgZXhwb3J0czogW1RleHRFZGl0b3JDb21wb25lbnRdXG59KVxuZXhwb3J0IGNsYXNzIFRleHRFZGl0b3JNb2R1bGUge1xuICBzdGF0aWMgZm9yUm9vdCgpIHtcbiAgICByZXR1cm4ge1xuICAgICAgbmdNb2R1bGU6IFRleHRFZGl0b3JNb2R1bGVcbiAgICB9O1xuICB9XG59XG4iXX0=
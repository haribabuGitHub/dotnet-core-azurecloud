import { ScriptCategoryListComponent } from './script-category-list/script-category-list.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { ScriptEditorHelper } from './script-editor-helper';
// import { ListComponent } from './../list/list.component';
import { ScriptEditorRoutes } from './script-editor.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ScriptEditorComponent } from './script-editor.component';
//import { AutofocusModule } from 'angular-autofocus-fix';
import {
  DxcButtonModule, DxcCodeEditorModule, DxcDateModule, DxcDialogModule, DxcInputTextModule,
  DxcLabelModule, DxcListModule, DxcModalFormModule, DxcSearchModule,
  DxcToolbarModule, DxcResourceModule, DxcSelectModule, DxcListSearchModule, DxcSubHeadingModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule} from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { EditorComponent } from './editor/editor.component';


@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
 //   AutofocusModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    MatFormFieldModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCodeEditorModule,
    ScriptEditorRoutes,
    DxcDialogModule,
    DxcSubHeadingModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcSelectModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule
  ],
  providers: [ScriptEditorHelper],
  declarations: [ScriptEditorComponent, EditorComponent, ScriptCategoryListComponent]
})
export class ScriptEditorModule { }

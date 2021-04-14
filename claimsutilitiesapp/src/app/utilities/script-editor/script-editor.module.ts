import { ScriptCategoryListComponent } from './script-category-list/script-category-list.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { ScriptEditorHelper } from './script-editor-helper';
// import { ListComponent } from './../list/list.component';
import { ScriptEditorRoutes } from './script-editor.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ScriptEditorComponent } from './script-editor.component';
import { AutofocusModule } from 'angular-autofocus-fix';
import {
  ButtonModule, CodeEditorModule, DatepickerModule, DialogModule, TextinputModule,
  LabelModule, ListModule, ModalFormModule, SearchModule,
  ToolbarModule, ResourceModule, DropdownModule, ListSearchModule, SubHeadingModule
} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule, MatTabsModule, MatSidenav, MatSidenavModule, MatNavList, MatGridListModule, MatListModule, MatTooltipModule, MatButtonModule, MatFormFieldModule } from '@angular/material';
import { EditorComponent } from './editor/editor.component';


@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    AutofocusModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    MatFormFieldModule,
    NgxMarkjsModule,
    ToolbarModule,
    ListModule,
    SearchModule,
    ResourceModule,
    ModalFormModule,
    CodeEditorModule,
    ScriptEditorRoutes,
    DialogModule,
    SubHeadingModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule
  ],
  providers: [ScriptEditorHelper],
  declarations: [ScriptEditorComponent, EditorComponent, ScriptCategoryListComponent]
})
export class ScriptEditorModule { }

import { AccordionComponent } from './accordion/accordion.component';
import { EditorComponent } from './editor/editor.component';
import { TreeComponent1 } from './tree/tree.component';
import { InfoTextComponent } from './info-text/info-text.component';
import { TextAreaComponent1 } from './text-area/text-area.component';
import { GridDemoComponent } from './grid-demo/grid-demo.component';
import { DatePickerComponent } from './date-picker/date-picker.component';
import { CrudGridDemoComponent } from './crud-grid-demo/crud-grid-demo.component';

import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';


const routes: Routes = [
  { path: 'grid', component: GridDemoComponent },
  { path: 'datepick', component: DatePickerComponent },
  {path: 'crudgrid',  component: CrudGridDemoComponent},
  { path: 'textarea', component: TextAreaComponent1 },
  { path: 'textinfo', component: InfoTextComponent },
  { path: 'tree', component: TreeComponent1 },
  { path: 'editor', component: EditorComponent },
  { path: 'accordian', component: AccordionComponent },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, onSameUrlNavigation: 'reload' }),
  ],
  exports: [RouterModule]
})
export class AppRoutingModule { }

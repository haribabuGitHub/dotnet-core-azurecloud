import { GridDemoComponent } from './grid-demo/grid-demo.component';
import { DatePickerComponent } from './date-picker/date-picker.component';


import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';


const routes: Routes = [
  {path: 'grid',  component: GridDemoComponent},
  {path: 'datepick',  component: DatePickerComponent}
];

@NgModule({
  imports: [RouterModule.forRoot(routes),
 ],
  exports: [RouterModule]
})
export class AppRoutingModule { }

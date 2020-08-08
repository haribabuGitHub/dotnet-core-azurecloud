import { GridDemoComponent } from './grid-demo/grid-demo.component';

import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';


const routes: Routes = [{path: 'grid',  component: GridDemoComponent}];

@NgModule({
  imports: [RouterModule.forRoot(routes),
 ],
  exports: [RouterModule]
})
export class AppRoutingModule { }

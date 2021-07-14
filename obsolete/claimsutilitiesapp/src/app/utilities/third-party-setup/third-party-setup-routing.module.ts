import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { InterfaceCodeMappingComponent } from './interface-code-mapping/interface-code-mapping.component';
import { ProcesscodemappingsComponent } from './processcodemappings/processcodemappings.component';
import { ThirdpartysetupComponent } from './thirdpartysetup/thirdpartysetup.component';


const routes: Routes = [

  { path: 'thirdpartysetup', component: ThirdpartysetupComponent, data: { title: 'thirdpartysetupparm' } },
  { path: 'processcodemapping/:id', component: ProcesscodemappingsComponent, data: { title: 'processcodemappingparm' } },
  { path: 'intefacecodemapping/:id', component: InterfaceCodeMappingComponent, data: { title: 'intefacecodemappingparm' } },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class ThirdPartySetupRoutingModule { }

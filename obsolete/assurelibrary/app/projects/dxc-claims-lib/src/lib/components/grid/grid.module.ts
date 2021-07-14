import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { GridComponent } from './grid.component';
import { CellrenderComponent } from './cellrender/cellrender.component';
import { GridService } from '../../services/grid/grid.service';
import { AgGridModule } from 'ag-grid-angular';
import {
  DXCDialogModule, DxcPaginatorModule, DXCSelectModule, DxcBoxModule,
  DxcCheckboxModule, DXCInputTextModule, DxcButtonModule
} from 'dxc-ngx-cdk';
import {
  MatMenuModule, MatListModule, MatSelectModule, MatChipsModule,
  MatAutocompleteModule, MatInputModule, MatIconModule, MatTooltipModule, MatCardModule
} from '@angular/material';
import { HttpClientModule } from '@angular/common/http';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { SearchComponent } from '../search/search.component';
import { PaginatorModule } from '../paginator/paginator.module';
import { GridHelper } from '../../helpers/grid/helper';
import { InfiniteScrollModule } from 'ngx-infinite-scroll';
import { SimplecellclickComponent } from './simplecellclickrenderer/simplecellclick.component';

@NgModule({
  declarations: [GridComponent, CellrenderComponent, SearchComponent, SimplecellclickComponent],
  imports: [
    CommonModule,
    CommonModule,
    InfiniteScrollModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientModule,
    MatIconModule,
    MatInputModule,
    MatAutocompleteModule,
    MatChipsModule,
    MatSelectModule,
    MatListModule,
    MatMenuModule,
    MatTooltipModule,
    MatCardModule,
    DxcCheckboxModule, DXCInputTextModule, DxcButtonModule,
    DxcBoxModule,
    DXCSelectModule,
    DXCDialogModule,
    PaginatorModule,
    ButtonModule,
    AgGridModule.withComponents([]),
  ],
  exports: [GridComponent],  
  entryComponents: [
    CellrenderComponent,
    SimplecellclickComponent
  ]
})
export class GridModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: GridModule,
      providers: [GridService, GridHelper]
    };
  }
}

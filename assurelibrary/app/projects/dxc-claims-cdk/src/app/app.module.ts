import { TextinputModule } from './../../../dxc-claims-lib/src/lib/components/textinput/textinput.module';
import { AccordionComponent } from './accordion/accordion.component';
import { AccordionModule } from './../../../dxc-claims-lib/src/lib/components/accordion/accordion.module';
import { FroalaEditorModule } from 'angular-froala-wysiwyg';
import { TextareaModule } from './../../../dxc-claims-lib/src/lib/components/textarea/textarea.module';
import { CookieService } from 'ngx-cookie-service';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { GridDemoComponent } from './grid-demo/grid-demo.component';
import { ResizeService } from './../../../dxc-claims-lib/src/lib/components/size-detector.service';
import { SizeDetectorComponent } from './../../../dxc-claims-lib/src/lib/components/size-detector/size-detector.component';
import { GridModule } from './../../../dxc-claims-lib/src/lib/components/grid/grid.module';
import { LookupModule } from './../../../dxc-claims-lib/src/lib/components/lookup/lookup.module';
import { BrowserModule } from '@angular/platform-browser';
import { NgModule, APP_INITIALIZER } from '@angular/core';
import { ThemeService } from 'dxc-ngx-cdk';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LabelModule } from './../../../dxc-claims-lib/src/lib/components/label/label.module';
import { MatTabsModule, MatInputModule, MatIconModule, MatRadioButton, MatRadioModule, MatProgressSpinnerModule, MatButtonModule, MatCardModule, MatCheckboxModule, MatSelectModule } from '@angular/material';
import { AssureclaimsCommonModule } from '../../../dxc-claims-lib/src/lib/dxc-claims-lib.module';
import { LocalStorageModule } from 'angular-2-local-storage';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';
import {
   DatepickerModule
} from '../../../dxc-claims-lib/src/lib/components/datepicker/datepicker.module';
import { DatePickerComponent } from './date-picker/date-picker.component';
import { CrudTableModule } from '../../../dxc-claims-lib/src/lib/components/crud-table/crud-table.module';
import { CrudGridDemoComponent } from './crud-grid-demo/crud-grid-demo.component';
import { TextAreaComponent1 } from './text-area/text-area.component';
import { InfoTextComponent } from './info-text/info-text.component';
import { TreeComponent1 } from './tree/tree.component';
import { TextEditorModule } from 'projects/dxc-claims-lib/src/public-api';
import { EditorComponent } from './editor/editor.component';
import { AppInitializer } from './app-initializer.service';
export function startupServiceFactory(startupService: AppInitializer) {
   return (): Promise<any> => {
     return startupService.loadConfig();
   };
 }
@NgModule({
   declarations: [
      AppComponent,
      SizeDetectorComponent,
      GridDemoComponent,
      DatePickerComponent,
      CrudGridDemoComponent,
      TextAreaComponent1,
      InfoTextComponent,
      TreeComponent1,
      EditorComponent,
      AccordionComponent
   ],
   imports: [
      BrowserModule,
      AppRoutingModule,
      ReactiveFormsModule,
      MatInputModule,
      MatCheckboxModule,
      MatButtonModule,
      FroalaEditorModule.forRoot(),
      MatTabsModule,
      MatIconModule,
      MatSelectModule,
      MatRadioModule,
      MatProgressSpinnerModule,
      MatCardModule,
      TextEditorModule,
      AssureclaimsCommonModule.forRoot(),
      LabelModule,
      LookupModule,
      GridModule,
      TextareaModule,
      NgxMatTimepickerModule,
      DatepickerModule,
      CrudTableModule,
      AccordionModule,
      TextinputModule,
      LocalStorageModule.forRoot({
         prefix: 'rma.csc.com',
         storageType: 'localStorage'
      })
   ],
   providers: [ResizeService, CookieService, AppInitializer,
      {
         provide: APP_INITIALIZER,
         useFactory: startupServiceFactory,
         deps: [AppInitializer],
         multi: true

       }
   ],
   bootstrap: [
      AppComponent
   ]
})
export class AppModule { }

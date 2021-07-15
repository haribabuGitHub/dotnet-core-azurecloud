import { LandingPageComponent } from './components/landing-page/landing-page.component';
import { MenuconfigurationModule } from './../menuconfiguration/menuconfiguration.module';
import { IframerComponent } from './components/iframer/iframer.component';
import { ErrorComponent } from './components/error/error.component';
import { SearchPipe } from './pipes/search.pipe';
import { AppNumberValidateDirective } from './validators/validation';
import { AppRoutingModule } from './app-routing.module';
import { NgModule, ModuleWithProviders, SkipSelf, Optional } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialogModule } from '@angular/material/dialog';
import { MatMenuModule } from '@angular/material/menu';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import {
  DxcGridModule, DxcLookupModule, DxcSpinnerModule,
  DxcConfirmationDialogModule,
  DxcSizeDetectorModule,
  DxcResizeService,
  DxcButtonModule, DxcSwitchModule, DxcAccordionGroupModule, DxcAccordionModule
} from '@dxc-technology/halstack-angular';
import { MainComponent } from './components/main/main.component';
import { FooterComponent } from './components/footer/footer.component';
import { HeaderComponent } from './components/header/header.component';
import { SidenavComponent } from './components/sidenav/sidenav.component';
import { ResourceRequestService } from '../core/services/service-request.service';
import { RouteNavigationService } from '../services/route-navigation.service';
import { NavigationBarComponent } from './components/navigation-bar/navigation-bar.component';
import {ThemePaletteComponent} from './components/theme-palette/theme-palette.component';
@NgModule({
  declarations: [HeaderComponent, FooterComponent, ThemePaletteComponent,
    SidenavComponent, MainComponent, AppNumberValidateDirective, ErrorComponent,
    NavigationBarComponent, LandingPageComponent, IframerComponent, SearchPipe
    // MenuComponent
  ],
  imports: [
    CommonModule,
    MatDialogModule,
    MatMenuModule,
    MatTabsModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatTooltipModule,
    MatButtonModule,
    MatCardModule,
    MatSlideToggleModule,
    AppRoutingModule,
    DxcSpinnerModule,
    MenuconfigurationModule,
    DxcGridModule.forRoot(), DxcLookupModule.forRoot(),
    DxcConfirmationDialogModule, DxcSizeDetectorModule,
    DxcButtonModule,
    DxcSwitchModule,
    DxcAccordionGroupModule, 
    DxcAccordionModule
  ],
  providers: [DxcResizeService],
  exports: [MainComponent]
})
export class CoreModule {
  constructor(@Optional() @SkipSelf() parentModule: CoreModule) {
    if (parentModule) {
      throw new Error(
        'CoreModule is already loaded. Import it in the AppModule only');
    }
  }
  static forRoot(): ModuleWithProviders<any> {
    return {
      ngModule: CoreModule,
      providers: [ResourceRequestService, RouteNavigationService, DxcResizeService]
    };
  }
}

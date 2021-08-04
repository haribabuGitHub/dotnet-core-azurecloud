import { Component, Inject } from '@angular/core';
import { darkTheme, lightTheme } from '../assets/themesProperties';
import { ThemeService, LocalStorageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import * as Color from "color";
import rgbHex from "rgb-hex";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'claims-core';
  constructor() {
  }

}

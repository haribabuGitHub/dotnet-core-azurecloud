import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AutoFroiAccordSetupComponent } from './auto-froi-accord-setup.component';

describe('AutoFroiAccordSetupComponent', () => {
  let component: AutoFroiAccordSetupComponent;
  let fixture: ComponentFixture<AutoFroiAccordSetupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AutoFroiAccordSetupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoFroiAccordSetupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

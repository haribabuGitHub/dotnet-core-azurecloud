import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CheckSetupSectionComponent } from './check-setup-section.component';

describe('CheckSetupSectionComponent', () => {
  let component: CheckSetupSectionComponent;
  let fixture: ComponentFixture<CheckSetupSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CheckSetupSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CheckSetupSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

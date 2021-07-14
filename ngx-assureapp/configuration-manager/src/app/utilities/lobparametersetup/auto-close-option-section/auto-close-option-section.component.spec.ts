import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AutoCloseOptionSectionComponent } from './auto-close-option-section.component';

describe('AutoCloseOptionSectionComponent', () => {
  let component: AutoCloseOptionSectionComponent;
  let fixture: ComponentFixture<AutoCloseOptionSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AutoCloseOptionSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoCloseOptionSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

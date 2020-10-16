import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AutoAdjustOptionsSectionComponent } from './auto-adjust-options-section.component';

describe('AutoAdjustOptionsSectionComponent', () => {
  let component: AutoAdjustOptionsSectionComponent;
  let fixture: ComponentFixture<AutoAdjustOptionsSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AutoAdjustOptionsSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AutoAdjustOptionsSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

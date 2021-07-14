import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { GlobalizationSettingSectionComponent } from './globalization-setting-section.component';

describe('GlobalizationSettingSectionComponent', () => {
  let component: GlobalizationSettingSectionComponent;
  let fixture: ComponentFixture<GlobalizationSettingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ GlobalizationSettingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(GlobalizationSettingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

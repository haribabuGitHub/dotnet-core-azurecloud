import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ParametersControlsComponent } from './parameters-controls.component';

describe('ParametersControlsComponent', () => {
  let component: ParametersControlsComponent;
  let fixture: ComponentFixture<ParametersControlsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ParametersControlsComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(ParametersControlsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

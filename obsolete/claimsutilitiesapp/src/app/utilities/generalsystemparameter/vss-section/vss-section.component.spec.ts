import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { VssSectionComponent } from './vss-section.component';

describe('VssSectionComponent', () => {
  let component: VssSectionComponent;
  let fixture: ComponentFixture<VssSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ VssSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(VssSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

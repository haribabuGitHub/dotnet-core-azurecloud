import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { CopartSectionComponent } from './copart-section.component';

describe('CopartSectionComponent', () => {
  let component: CopartSectionComponent;
  let fixture: ComponentFixture<CopartSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ CopartSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(CopartSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

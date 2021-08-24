import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { MmseaMedicareComponent } from './mmsea-medicare.component';

describe('MmseaMedicareComponent', () => {
  let component: MmseaMedicareComponent;
  let fixture: ComponentFixture<MmseaMedicareComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ MmseaMedicareComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(MmseaMedicareComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

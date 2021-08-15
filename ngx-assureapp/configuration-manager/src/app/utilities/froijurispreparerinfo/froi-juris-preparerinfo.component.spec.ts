import { async, ComponentFixture, TestBed } from '@angular/core/testing';
import { FroiJurisPreparerinfoComponent } from './froi-juris-preparerinfo.component';

describe('FroiJurisPreparerinfoComponent', () => {
  let component: FroiJurisPreparerinfoComponent;
  let fixture: ComponentFixture<FroiJurisPreparerinfoComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ FroiJurisPreparerinfoComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(FroiJurisPreparerinfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
